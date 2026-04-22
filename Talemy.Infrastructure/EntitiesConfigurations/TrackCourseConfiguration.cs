// TrackCourseConfiguration.cs
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Talemy.Core.Entities;

public class TrackCourseConfiguration : IEntityTypeConfiguration<TrackCourse>
{
    public void Configure(EntityTypeBuilder<TrackCourse> builder)
    {
        builder.ToTable("TrackCourses");

        // Composite PK
        builder.HasKey(tc => new { tc.ProfessionalTrackId, tc.CourseId });

        builder.Property(tc => tc.Order)
            .IsRequired();

        // Unique — مينفعش كورسين بنفس الترتيب في نفس المسار
        builder.HasIndex(tc => new { tc.ProfessionalTrackId, tc.Order })
            .IsUnique();

        builder.HasOne(tc => tc.Course)
            .WithMany(c => c.TrackCourses)
            .HasForeignKey(tc => tc.CourseId)
            .OnDelete(DeleteBehavior.Cascade); // لما تخذف تراك كورس احذف الكورس المرتبط بيه
    }
}