using BallastTest.Domain.Ballast;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BallastTest.Infrastructure.Persistence.Configurations;

public class BallastRecordConfiguration : IEntityTypeConfiguration<BallastRecord>
{
    public void Configure(EntityTypeBuilder<BallastRecord> builder)
    {
        builder.HasKey(r => r.Id);

        builder.Property(r => r.Id)
            .HasConversion(id => id.Value, value => new BallastRecordId(value))
            .ValueGeneratedOnAdd();

        builder.ComplexProperty(r => r.Range, range =>
        {
            range.Property(r => r.LesserValue).HasColumnName("LesserValue");
            range.Property(r => r.UpperValue).HasColumnName("UpperValue");
        });

        builder.Property(r => r.ContactEmail)
            .HasConversion(e => e != null ? e.Value : null, v => v != null ? new EmailAddress(v) : null)
            .HasColumnName("ContactEmail")
            .HasMaxLength(200);

        builder.HasIndex("ContactEmail").IsUnique();

        builder.Property(r => r.RecordedAt);

        builder.Ignore(r => r.DomainEvents);
    }
}
