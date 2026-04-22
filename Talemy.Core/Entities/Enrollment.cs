using Talemy.Core.EntityInterfacesSupport;
using Talemy.Core.Exceptions;

namespace Talemy.Core.Entities
{
    public class Enrollment : IEntity
    {
        public int Id { get; private set; }
        public int StudentId { get; private set; }
        public int CourseId { get; private set; }
        public DateTime EnrolledAt { get; private set; }
        public bool IsActive { get; private set; }

        // Navigation Properties
        public User Student { get; private set; } = null!;
        public Course Course { get; private set; } = null!;

        private readonly List<VideoProgress> _videoProgresses = new();
        public IReadOnlyCollection<VideoProgress> VideoProgresses => _videoProgresses.AsReadOnly();

        // Computed
        public int CompletedVideosCount => _videoProgresses.Count(v => v.IsCompleted);

        private Enrollment() { }

        public static Enrollment Create(int studentId, int courseId)
        {
            if (studentId <= 0)
                throw new DomainException("معرف الطالب غير صحيح");

            if (courseId <= 0)
                throw new DomainException("معرف الكورس غير صحيح");

            return new Enrollment
            {
                StudentId = studentId,
                CourseId = courseId,
                EnrolledAt = DateTime.UtcNow,
                IsActive = true
            };
        }

        public void Deactivate()
        {
            if (!IsActive)
                throw new DomainException("الاشتراك موقوف بالفعل");

            IsActive = false;
        }
    }
}