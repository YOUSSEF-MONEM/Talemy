// IUnitOfWork.cs
using Talemy.Core.IRepositories;

namespace Talemy.Core
{
    public interface IUnitOfWork
    {
        IUserRepository Users { get; }
        ICourseRepository Courses { get; }
        IProfessionalTrackRepository ProfessionalTracks { get; }
        IVideoRepository Videos { get; }
        IEnrollmentRepository Enrollments { get; }
        IGuardianRepository Guardians { get; }
        IVideoProgressRepository VideoProgresses { get; }
        IPaymentRepository Payments { get; }
        IConversationRepository Conversations { get; }
        IMessageRepository Messages { get; }

        /// <summary>حفظ كل التغييرات async</summary>
        Task<int> SaveChangesAsync();

        /// <summary>حفظ كل التغييرات sync</summary>
        int SaveChanges();
    }
}