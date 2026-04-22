using Talemy.Core.Exceptions;

namespace Talemy.Core.Entities
{
    public class GuardianStudent
    {
        public int GuardianId { get; private set; }
        public int StudentId { get; private set; }
        public DateTime CreatedAt { get; private set; }

        // Navigation Properties
        public User Guardian { get; private set; } = null!;
        public User Student { get; private set; } = null!;

        private GuardianStudent() { }

        public static GuardianStudent Create(int guardianId, int studentId)
        {
            if (guardianId <= 0)
                throw new DomainException("معرف الواصي غير صحيح");

            if (studentId <= 0)
                throw new DomainException("معرف الطالب غير صحيح");

            if (guardianId == studentId)
                throw new DomainException("لا يمكن للمستخدم أن يكون واصياً على نفسه");

            return new GuardianStudent
            {
                GuardianId = guardianId,
                StudentId = studentId,
                CreatedAt = DateTime.UtcNow
            };
        }
    }
}