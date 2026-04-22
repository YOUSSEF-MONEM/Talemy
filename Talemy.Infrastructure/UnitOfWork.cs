// UnitOfWork.cs
using Talemy.Core;
using Talemy.Core.IRepositories;
using Talemy.Infrastructure;
using Talemy.Infrastructure.Repositories;

public class UnitOfWork : IUnitOfWork
{
    private readonly TalemyDbContext _context;

    private IUserRepository? _users;
    private ICourseRepository? _courses;
    private IProfessionalTrackRepository? _professionalTracks;
    private IVideoRepository? _videos;
    private IEnrollmentRepository? _enrollments;
    private IGuardianRepository? _guardians;
    private IVideoProgressRepository? _videoProgresses;
    private IPaymentRepository? _payments;
    private IConversationRepository? _conversations;
    private IMessageRepository? _messages;

    public UnitOfWork(TalemyDbContext context)
    {
        _context = context ?? throw new ArgumentNullException(nameof(context));
    }

    /// <summary>Repository الخاص بالمستخدمين</summary>
    public IUserRepository Users =>
        _users ??= new UserRepository(_context);

    /// <summary>Repository الخاص بالكورسات</summary>
    public ICourseRepository Courses =>
        _courses ??= new CourseRepository(_context);

    /// <summary>Repository الخاص بالمسارات المهنية</summary>
    public IProfessionalTrackRepository ProfessionalTracks =>
        _professionalTracks ??= new ProfessionalTrackRepository(_context);

    /// <summary>Repository الخاص بالفيديوهات</summary>
    public IVideoRepository Videos =>
        _videos ??= new VideoRepository(_context);

    /// <summary>Repository الخاص بالاشتراكات</summary>
    public IEnrollmentRepository Enrollments =>
        _enrollments ??= new EnrollmentRepository(_context);

    /// <summary>Repository الخاص بعلاقات الـ Guardian</summary>
    public IGuardianRepository Guardians =>
        _guardians ??= new GuardianRepository(_context);

    /// <summary>Repository الخاص بتقدم الفيديوهات</summary>
    public IVideoProgressRepository VideoProgresses =>
        _videoProgresses ??= new VideoProgressRepository(_context);

    /// <summary>حفظ كل التغييرات async</summary>
    public async Task<int> SaveChangesAsync() =>
        await _context.SaveChangesAsync();

    public IPaymentRepository Payments =>
    _payments ??= new PaymentRepository(_context);

    public IConversationRepository Conversations =>
    _conversations ??= new ConversationRepository(_context);

    public IMessageRepository Messages =>
        _messages ??= new MessageRepository(_context);

    /// <summary>حفظ كل التغييرات sync</summary>
    public int SaveChanges() =>
        _context.SaveChanges();
}