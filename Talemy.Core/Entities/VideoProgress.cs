using Talemy.Core.EntityInterfacesSupport;
using Talemy.Core.Exceptions;

namespace Talemy.Core.Entities
{
    public class VideoProgress : IEntity
    {
        public int Id { get; private set; }
        public int EnrollmentId { get; private set; }
        public int VideoId { get; private set; }
        public bool IsCompleted { get; private set; }
        public DateTime? WatchedAt { get; private set; }

        // Navigation Properties
        public Enrollment Enrollment { get; private set; } = null!;
        public Video Video { get; private set; } = null!;

        private VideoProgress() { }

        public static VideoProgress Create(int enrollmentId, int videoId)
        {
            if (enrollmentId <= 0)
                throw new DomainException("معرف الاشتراك غير صحيح");

            if (videoId <= 0)
                throw new DomainException("معرف الفيديو غير صحيح");

            return new VideoProgress
            {
                EnrollmentId = enrollmentId,
                VideoId = videoId,
                IsCompleted = false,
                WatchedAt = null
            };
        }

        // الطالب خلص مشاهدة الفيديو
        public void MarkAsCompleted()
        {
            if (IsCompleted)
                throw new DomainException("الفيديو مكتمل بالفعل");

            IsCompleted = true;
            WatchedAt = DateTime.UtcNow;
        }
    }
}