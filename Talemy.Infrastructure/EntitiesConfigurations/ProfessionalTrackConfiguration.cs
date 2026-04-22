// ProfessionalTrackConfiguration.cs
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Talemy.Core.Entities;

public class ProfessionalTrackConfiguration : IEntityTypeConfiguration<ProfessionalTrack>
{
    public void Configure(EntityTypeBuilder<ProfessionalTrack> builder)
    {
        builder.ToTable("ProfessionalTracks");

        builder.HasKey(t => t.Id);

        builder.Property(t => t.Name)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(t => t.Description)
            .HasMaxLength(1000);

        builder.Property(t => t.ImageUrl)
            .HasMaxLength(500);

        builder.Property(t => t.IsActive)
            .IsRequired()
            .HasDefaultValue(true);

        builder.Property(t => t.CreatedAt)
            .IsRequired();

        builder.Property(t => t.UpdatedAt);

        // TrackCourses
        builder.HasMany(t => t.TrackCourses)
            .WithOne(tc => tc.Track)
            .HasForeignKey(tc => tc.ProfessionalTrackId)
            .OnDelete(DeleteBehavior.Cascade); // لما تحذف تراك احذف كل التراك كورسز الخاصه بيه
    }
}