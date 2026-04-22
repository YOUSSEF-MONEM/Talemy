using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;
using Talemy.Core.Entities;

namespace Talemy.Infrastructure.EntitiesConfigurations
{
    // VideoProgressConfiguration.cs
    public class VideoProgressConfiguration : IEntityTypeConfiguration<VideoProgress>
    {
        public void Configure(EntityTypeBuilder<VideoProgress> builder)
        {
            builder.ToTable("VideoProgresses");

            builder.HasKey(vp => vp.Id);

            builder.Property(vp => vp.IsCompleted)
                .IsRequired()
                .HasDefaultValue(false);

            builder.Property(vp => vp.WatchedAt);

            // Unique — progress واحد لكل فيديو في كل enrollment
            builder.HasIndex(vp => new { vp.EnrollmentId, vp.VideoId })
                .IsUnique();

            builder.HasOne(vp => vp.Video)
                .WithMany()
                .HasForeignKey(vp => vp.VideoId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
