// VideoConfiguration.cs
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Talemy.Core.Entities;

public class VideoConfiguration : IEntityTypeConfiguration<Video>
{
    public void Configure(EntityTypeBuilder<Video> builder)
    {
        builder.ToTable("Videos");

        builder.HasKey(v => v.Id);

        builder.Property(v => v.Title)
            .IsRequired()
            .HasMaxLength(200);

        builder.Property(v => v.Description)
            .IsRequired()
            .HasMaxLength(1000);

        builder.Property(v => v.Url)
            .IsRequired()
            .HasMaxLength(500);

        builder.Property(v => v.Order)
            .IsRequired();

        builder.Property(v => v.IsFree)
            .IsRequired()
            .HasDefaultValue(false);

        builder.Property(v => v.CreatedAt)
            .IsRequired();

        // Unique — مينفعش فيديوهين بنفس الترتيب في نفس الكورس
        builder.HasIndex(v => new { v.CourseId, v.Order })
            .IsUnique();
    }
}