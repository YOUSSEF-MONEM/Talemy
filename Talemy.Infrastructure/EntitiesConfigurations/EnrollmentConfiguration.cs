using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;
using Talemy.Core.Entities;

namespace Talemy.Infrastructure.EntitiesConfigurations
{
    // EnrollmentConfiguration.cs
    public class EnrollmentConfiguration : IEntityTypeConfiguration<Enrollment>
    {
        public void Configure(EntityTypeBuilder<Enrollment> builder)
        {
            builder.ToTable("Enrollments");

            builder.HasKey(e => e.Id);

            builder.Property(e => e.EnrolledAt).IsRequired();

            builder.Property(e => e.IsActive)
                .IsRequired()
                .HasDefaultValue(true);

            // Unique — الطالب مينفعش يشترك في نفس الكورس مرتين
            builder.HasIndex(e => new { e.StudentId, e.CourseId })
                .IsUnique();

            builder.HasOne(e => e.Student)
                .WithMany()
                .HasForeignKey(e => e.StudentId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(e => e.Course)
                .WithMany()
                .HasForeignKey(e => e.CourseId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasMany(e => e.VideoProgresses)
                .WithOne(vp => vp.Enrollment)
                .HasForeignKey(vp => vp.EnrollmentId)
                .OnDelete(DeleteBehavior.Cascade);

            // Ignore computed property
            builder.Ignore(e => e.CompletedVideosCount);
        }
    }
}
