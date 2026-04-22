// CourseConfiguration.cs
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Talemy.Core.Entities;

public class CourseConfiguration : IEntityTypeConfiguration<Course>
{
    public void Configure(EntityTypeBuilder<Course> builder)
    {
        builder.ToTable("Courses");

        builder.HasKey(c => c.Id);

        builder.Property(c => c.Title)
            .IsRequired()
            .HasMaxLength(200);

        builder.Property(c => c.Description)
            .HasMaxLength(2000);

        builder.Property(c => c.ImageUrl)
            .HasMaxLength(500);

        builder.Property(c => c.Price)
            .IsRequired()
            .HasColumnType("decimal(18,2)");

        builder.Property(c => c.IsPublished)
            .IsRequired()
            .HasDefaultValue(false);

        builder.Property(c => c.Stage)
            .HasConversion<string>()
            .HasMaxLength(50);

        builder.Property(c => c.Term)
            .HasConversion<string>()
            .HasMaxLength(20);

        builder.Property(c => c.YearNumber);

        builder.Property(c => c.CreatedAt)
            .IsRequired();

        builder.Property(c => c.UpdatedAt);

        // Ignore computed property
        builder.Ignore(c => c.IsFree);

        // Instructor FK
        builder.HasOne(c => c.Instructor)
            .WithMany()
            .HasForeignKey(c => c.InstructorId)
            .OnDelete(DeleteBehavior.Restrict); // لما احذف ال Instructor مش ترضي غير لما يكون مفيش Courses ليه

        // Videos
        builder.HasMany(c => c.Videos)
            .WithOne(v => v.Course)
            .HasForeignKey(v => v.CourseId)
            .OnDelete(DeleteBehavior.Cascade); // لما تحذف كورس احذف كل الفيديوز الخاصه بيه
    }
}