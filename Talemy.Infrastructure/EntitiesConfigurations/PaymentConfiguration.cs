using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Talemy.Core.Entities;

namespace Talemy.Infrastructure.EntitiesConfigurations
{
    public class PaymentConfiguration : IEntityTypeConfiguration<Payment>
    {
        public void Configure(EntityTypeBuilder<Payment> builder)
        {
            builder.ToTable("Payments");

            builder.HasKey(p => p.Id);

            builder.Property(p => p.Amount)
                .IsRequired()
                .HasColumnType("decimal(18,2)");

            builder.Property(p => p.Status)
                .IsRequired()
                .HasConversion<string>()
                .HasMaxLength(20);

            builder.Property(p => p.PaymobOrderId)
                .HasMaxLength(200);

            builder.HasIndex(p => p.PaymobOrderId)
                .IsUnique()
                .HasFilter("[PaymobOrderId] IS NOT NULL");

            builder.Property(p => p.PaymobTransactionId)
                .HasMaxLength(200);

            builder.HasIndex(p => p.PaymobTransactionId)
                .IsUnique()
                .HasFilter("[PaymobTransactionId] IS NOT NULL");

            builder.Property(p => p.CreatedAt).IsRequired();
            builder.Property(p => p.PaidAt);

            builder.Ignore(p => p.IsSuccessful);

            builder.HasOne(p => p.Student)
                .WithMany()
                .HasForeignKey(p => p.StudentId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(p => p.Course)
                .WithMany()
                .HasForeignKey(p => p.CourseId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}