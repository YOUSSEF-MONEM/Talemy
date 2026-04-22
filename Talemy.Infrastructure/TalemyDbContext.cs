using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;
using Talemy.Core.Entities;

namespace Talemy.Infrastructure
{
    public class TalemyDbContext : DbContext
    {
        public TalemyDbContext(DbContextOptions<TalemyDbContext> options) : base(options)
        {
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            //new CourseConfiguration().Configure(modelBuilder.Entity<Course>());
            //new ProfessionalTrackConfiguration().Configure(modelBuilder.Entity<ProfessionalTrack>());
            //new RefreshTokenConfiguration().Configure(modelBuilder.Entity<RefreshToken>());
            //new TrackCourseConfiguration().Configure(modelBuilder.Entity<TrackCourse>());
            //new UserConfiguration().Configure(modelBuilder.Entity<User>());
            //new UserRolesConfiguration().Configure(modelBuilder.Entity<UserRoles>());
            //new VideoConfiguration().Configure(modelBuilder.Entity<Video>());

            // ✅ بيلاقي كل IEntityTypeConfiguration تلقائياً في نفس الـ Assembly
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(TalemyDbContext).Assembly);
        }

        public DbSet<User> Users => Set<User>();
        public DbSet<UserRoles> Roles => Set<UserRoles>();
        public DbSet<RefreshToken> RefreshTokens => Set<RefreshToken>();
        
        public DbSet<ProfessionalTrack> ProfessionalTracks => Set<ProfessionalTrack>();
        public DbSet<TrackCourse> TrackCourse => Set<TrackCourse>();
        public DbSet<Course> Courses => Set<Course>();
        public DbSet<Video> Videos => Set<Video>();

        public DbSet<GuardianStudent> GuardianStudents => Set<GuardianStudent>();
        public DbSet<Enrollment> Enrollments => Set<Enrollment>();
        public DbSet<VideoProgress> VideoProgresses => Set<VideoProgress>();
        public DbSet<Payment> Payments => Set<Payment>();
        public DbSet<Conversation> Conversations => Set<Conversation>();
        public DbSet<Message> Messages => Set<Message>();



    }
}

//بدل دي خدناها من ال Program.cs بالحقن زي ما انت شايف في الكونستراكتور عشان الامان و علشان نقدر نغيرها في ال appsettings.json
//protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
//{
//    optionsBuilder.UseSqlServer("Server=.;Database=TalemyDb;Trusted_Connection=True;");
//} 