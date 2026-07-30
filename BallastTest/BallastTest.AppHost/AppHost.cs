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
                    
                    CREATE TABLE PLAYGROUND (
                         ID INT PRIMARY KEY IDENTITY (1,1),
                         LESSER_VALUE INT NOT NULL,
                         UPPER_VALUE INT NOT NULL,
                         EMAIL_ADDRESSS NVARCHAR(200),
                         DATE_RECORDED DATETIME NOT NULL
                         )
                    
                    
                    GO
                    
                    -- CONSTRAINTS TO BE ENFORCED IN THE DATABASE / JUST FOR FUN
                    ALTER TABLE PLAYGROUND ADD CONSTRAINT CK_LESSER_ISLESSER  CHECK (LESSER_VALUE >= 0)
                    ALTER TABLE PLAYGROUND ADD CONSTRAINT CK_UPPER_ISGREATER CHECK (UPPER_VALUE <= 0)
                    ALTER TABLE PLAYGROUND ADD CONSTRAINT UK_UNIQUE_EMAIL_ADDRESS UNIQUE (EMAIL_ADDRESSS)
                    ALTER TABLE PLAYGROUND ADD CONSTRAINT DF_DATE_RECORD DEFAULT GETDATE() FOR DATE_RECORDED
                    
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



builder.Build().Run();



