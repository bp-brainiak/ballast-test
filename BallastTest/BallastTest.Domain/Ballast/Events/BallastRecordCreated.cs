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

using BallastTest.Domain.Common;

namespace BallastTest.Domain.Ballast.Events;

public sealed record BallastRecordCreated(
    int RecordId,
    EmailAddress? EmailAddress,
    DateTimeOffset RecordedAt) : IDomainEvent
{
    public DateTimeOffset OccurredAt => RecordedAt;
}
