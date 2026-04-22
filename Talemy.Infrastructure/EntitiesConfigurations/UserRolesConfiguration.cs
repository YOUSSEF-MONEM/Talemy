// UserRolesConfiguration.cs
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Talemy.Core.Entities;

public class UserRolesConfiguration : IEntityTypeConfiguration<UserRoles>
{
    public void Configure(EntityTypeBuilder<UserRoles> builder)
    {
        builder.ToTable("UserRoles");

        // Composite PK — مفيش معنى لـ Id هنا
        builder.HasKey(r => new { r.UserId, r.Role });

        builder.Property(r => r.Role)
            .IsRequired()
            .HasConversion<string>();

        builder.Property(r => r.AssignedAt)
            .IsRequired();
    }
}