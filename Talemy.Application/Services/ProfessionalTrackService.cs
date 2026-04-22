// ProfessionalTrackService.cs
using Talemy.Application.DTOs.Tracks;
using Talemy.Application.InterfacesServices;
using Talemy.Core;
using Talemy.Core.Entities;
using Talemy.Core.Exceptions;

namespace Talemy.Application.Services
{
    public class ProfessionalTrackService(IUnitOfWork _uow) : IProfessionalTrackService
    {
        /// <summary>جلب كل المسارات النشطة</summary>
        public async Task<IReadOnlyList<ProfessionalTrackDto>> GetActiveTracksAsync(
            int page = 1, int pageSize = 20)
        {
            var tracks = await _uow.ProfessionalTracks.GetActiveTracksAsync(page, pageSize);
            return tracks.Select(MapToDto).ToList();
        }

        /// <summary>جلب مسار بالتفاصيل والكورسات</summary>
        public async Task<ProfessionalTrackDetailsDto> GetTrackDetailsAsync(int trackId)
        {
            var track = await _uow.ProfessionalTracks.GetTrackWithCoursesAsync(trackId)
                ?? throw new NotFoundException("ProfessionalTrack", trackId);

            return MapToDetailsDto(track);
        }

        /// <summary>إنشاء مسار جديد — للأدمن</summary>
        public async Task<ProfessionalTrackDto> CreateTrackAsync(CreateProfessionalTrackDto dto)
        {
            if (await _uow.ProfessionalTracks.ExistsByNameAsync(dto.Name))
                throw new BadRequestException("يوجد مسار بنفس الاسم بالفعل");

            var track = ProfessionalTrack.Create(dto.Name, dto.Description, dto.ImageUrl);

            await _uow.ProfessionalTracks.AddAsync(track);
            await _uow.SaveChangesAsync();

            return MapToDto(track);
        }

        /// <summary>تعديل مسار — للأدمن</summary>
        public async Task UpdateTrackAsync(int trackId, UpdateProfessionalTrackDto dto)
        {
            var track = await _uow.ProfessionalTracks.GetByIdAsync(trackId)
                ?? throw new NotFoundException("ProfessionalTrack", trackId);

            track.Update(dto.Name, dto.Description, dto.ImageUrl);
            await _uow.SaveChangesAsync();
        }

        /// <summary>إضافة كورس للمسار بترتيب معين — للأدمن</summary>
        public async Task AddCourseToTrackAsync(int trackId, AddCourseToTrackDto dto)
        {
            var track = await _uow.ProfessionalTracks.GetTrackWithCoursesAsync(trackId)
                ?? throw new NotFoundException("ProfessionalTrack", trackId);

            var courseExists = await _uow.Courses.GetByIdAsync(dto.CourseId);
            if (courseExists is null)
                throw new NotFoundException("Course", dto.CourseId);

            track.AddCourse(dto.CourseId, dto.Order);
            await _uow.SaveChangesAsync();
        }

        /// <summary>إزالة كورس من المسار — للأدمن</summary>
        public async Task RemoveCourseFromTrackAsync(int trackId, int courseId)
        {
            var track = await _uow.ProfessionalTracks.GetTrackWithCoursesAsync(trackId)
                ?? throw new NotFoundException("ProfessionalTrack", trackId);

            track.RemoveCourse(courseId);
            await _uow.SaveChangesAsync();
        }

        /// <summary>تغيير ترتيب كورس في المسار — للأدمن</summary>
        public async Task MoveCourseInTrackAsync(int trackId, MoveCourseInTrackDto dto)
        {
            var track = await _uow.ProfessionalTracks.GetTrackWithCoursesAsync(trackId)
                ?? throw new NotFoundException("ProfessionalTrack", trackId);

            track.MoveCourse(dto.CourseId, dto.NewOrder);
            await _uow.SaveChangesAsync();
        }

        /// <summary>تفعيل مسار — للأدمن</summary>
        public async Task ActivateTrackAsync(int trackId)
        {
            var track = await _uow.ProfessionalTracks.GetByIdAsync(trackId)
                ?? throw new NotFoundException("ProfessionalTrack", trackId);

            track.Activate();
            await _uow.SaveChangesAsync();
        }

        /// <summary>إيقاف مسار — للأدمن</summary>
        public async Task DeactivateTrackAsync(int trackId)
        {
            var track = await _uow.ProfessionalTracks.GetByIdAsync(trackId)
                ?? throw new NotFoundException("ProfessionalTrack", trackId);

            track.Deactivate();
            await _uow.SaveChangesAsync();
        }

        // ══ Mappers ═══════════════════════════════════════

        private static ProfessionalTrackDto MapToDto(ProfessionalTrack track) => new()
        {
            Id = track.Id,
            Name = track.Name,
            Description = track.Description,
            ImageUrl = track.ImageUrl,
            IsActive = track.IsActive,
            CourseCount = track.TrackCourses.Count
        };

        private static ProfessionalTrackDetailsDto MapToDetailsDto(ProfessionalTrack track) => new()
        {
            Id = track.Id,
            Name = track.Name,
            Description = track.Description,
            ImageUrl = track.ImageUrl,
            IsActive = track.IsActive,
            CourseCount = track.TrackCourses.Count,
            Courses = track.TrackCourses
                .OrderBy(tc => tc.Order)
                .Select(tc => new TrackCourseDto
                {
                    CourseId = tc.CourseId,
                    Title = tc.Course.Title,
                    Price = tc.Course.Price,
                    IsFree = tc.Course.IsFree,
                    Order = tc.Order
                }).ToList()
        };
    }
}