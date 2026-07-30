// (c) 2026 Ulises Ruz Puga
// This file is part of BallastTest.
// 
// BallastTest is free software: you can redistribute it and/or modify
// it under the terms of the GNU General Public License as published by
// the Free Software Foundation, either version 2 of the License, or
// (at your option) any later version.
// 
// BallastTest is distributed in the hope that it will be useful,
// but WITHOUT ANY WARRANTY; without even the implied warranty of
// MERCHANTABILITY or FITNESS FOR A PARTICULAR PURPOSE.  See the
// GNU General Public License for more details.

using Microsoft.IdentityModel.Tokens;

var builder = DistributedApplication.CreateBuilder(args);

var sql = builder.AddSqlServer("sql")
    .WithLifetime(ContainerLifetime.Persistent);

// LET'S INIT THE DATABASE

string database_name = "BALLLAST-DATABASE";
var SQL_SCRIPT = $$"""

                    IF NOT EXISTS (SELECT 1 FROM sys.databases WHERE name = 'BALLLAST-DATABASE')
                    BEGIN
                        EXEC('CREATE DATABASE [BALLLAST-DATABASE]');
                    END
                    GO

                    USE [BALLLAST-DATABASE]
                    GO

                    IF NOT EXISTS (SELECT 1 FROM sys.tables WHERE name = 'BallastRecords')
                    BEGIN
                        CREATE TABLE BallastRecords (
                            Id INT PRIMARY KEY IDENTITY(1,1),
                            LesserValue INT NOT NULL,
                            UpperValue INT NOT NULL,
                            ContactEmail NVARCHAR(200) NULL,
                            RecordedAt DATETIMEOFFSET NOT NULL
                        )
                    END

                    GO

                    -- DOMAIN INVARIANTS ENFORCED AT THE DATABASE LEVEL
                    ALTER TABLE BallastRecords ADD CONSTRAINT CK_BallastRecords_LesserValue CHECK (LesserValue <= 0)
                    ALTER TABLE BallastRecords ADD CONSTRAINT CK_BallastRecords_UpperValue CHECK (UpperValue >= 0)
                    ALTER TABLE BallastRecords ADD CONSTRAINT UQ_BallastRecords_ContactEmail UNIQUE (ContactEmail)

                    """;


var db = sql.AddDatabase(database_name).WithCreationScript(SQL_SCRIPT);

var apiService = builder.AddProject<Projects.BallastTest_ApiService>("apiservice")
        .WithEnvironment(context =>
        {
            context.EnvironmentVariables["SQL_HOST"] = sql.Resource.PrimaryEndpoint.Property(EndpointProperty.Host);
            context.EnvironmentVariables["SQL_PORT"] = sql.Resource.PrimaryEndpoint.Property(EndpointProperty.Port);
            context.EnvironmentVariables["SQL_PASSWORD"] = sql.Resource.PasswordParameter;
            context.EnvironmentVariables["SQL_DATABASE"] = db.Resource.DatabaseName;
        })
    .WithReference(db)
    .WaitFor(db)
    .WithHttpHealthCheck("/health");

var ngApplication = builder.AddNpmApp("angular-material-frontend", "../../BallastFront")
    .WithHttpEndpoint(env: "PORT", port: 4200)
    .WithReference(apiService)
    .WaitFor(apiService);

builder.Build().Run();
