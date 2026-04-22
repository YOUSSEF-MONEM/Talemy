using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;
using Talemy.Core.Entities;

namespace Talemy.Infrastructure.EntitiesConfigurations
{
    // GuardianStudentConfiguration.cs
    public class GuardianStudentConfiguration : IEntityTypeConfiguration<GuardianStudent>
    {
        public void Configure(EntityTypeBuilder<GuardianStudent> builder)
        {
            builder.ToTable("GuardianStudents");

            builder.HasKey(gs => new { gs.GuardianId, gs.StudentId });

            builder.Property(gs => gs.CreatedAt).IsRequired();

            builder.HasOne(gs => gs.Guardian)
                .WithMany()
                .HasForeignKey(gs => gs.GuardianId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(gs => gs.Student)
                .WithMany()
                .HasForeignKey(gs => gs.StudentId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
