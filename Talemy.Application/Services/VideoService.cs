// VideoService.cs
using Talemy.Application.DTOs.Courses;
using Talemy.Application.DTOs.Videos;
using Talemy.Application.InterfacesServices;
using Talemy.Core;
using Talemy.Core.Entities;
using Talemy.Core.Exceptions;

namespace Talemy.Application.Services
{
    public class VideoService(IUnitOfWork _uow) : IVideoService
    {
        /// <summary>جلب كل فيديوهات كورس مرتبة</summary>
        public async Task<IReadOnlyList<VideoDto>> GetCourseVideosAsync(int courseId)
        {
            var videos = await _uow.Videos.GetByCourseAsync(courseId);
            return videos.Select(MapToDto).ToList();
        }

        /// <summary>إضافة فيديو لكورس — للمدرس</summary>
        public async Task<VideoDto> AddVideoAsync(int courseId, int instructorId, CreateVideoDto dto)
        {
            var course = await _uow.Courses.GetByIdAsync(courseId)
                ?? throw new NotFoundException("Course", courseId);

            if (course.InstructorId != instructorId)
                throw new ForbiddenException("ليس لديك صلاحية إضافة فيديو لهذا الكورس");

            // الـ Order بيكون آخر order + 1 تلقائياً
            var lastOrder = await _uow.Videos.GetLastOrderByCourseAsync(courseId);

            var video = Video.Create(
                dto.Title, dto.Description, dto.Url,
                lastOrder + 1, courseId, dto.IsFree);

            await _uow.Videos.AddAsync(video);
            await _uow.SaveChangesAsync();

            return MapToDto(video);
        }

        /// <summary>تعديل فيديو — للمدرس</summary>
        public async Task UpdateVideoAsync(int videoId, int instructorId, UpdateVideoDto dto)
        {
            var video = await _uow.Videos.GetByIdAsync(videoId)
                ?? throw new NotFoundException("Video", videoId);

            var course = await _uow.Courses.GetByIdAsync(video.CourseId)
                ?? throw new NotFoundException("Course", video.CourseId);

            if (course.InstructorId != instructorId)
                throw new ForbiddenException("ليس لديك صلاحية تعديل هذا الفيديو");

            // لو بيغير الـ Order — تحقق إنه مش موجود
            if (dto.Order != video.Order &&
                await _uow.Videos.OrderExistsInCourseAsync(video.CourseId, dto.Order))
                throw new BadRequestException("يوجد فيديو بنفس الترتيب في هذا الكورس");

            video.Update(dto.Title, dto.Description, dto.Url, dto.Order, dto.IsFree);
            await _uow.SaveChangesAsync();
        }

        /// <summary>حذف فيديو — للمدرس أو الأدمن</summary>
        public async Task DeleteVideoAsync(int videoId, int requesterId)
        {
            var video = await _uow.Videos.GetByIdAsync(videoId)
                ?? throw new NotFoundException("Video", videoId);

            var course = await _uow.Courses.GetByIdAsync(video.CourseId)
                ?? throw new NotFoundException("Course", video.CourseId);

            if (course.InstructorId != requesterId)
                throw new ForbiddenException("ليس لديك صلاحية حذف هذا الفيديو");

            _uow.Videos.Delete(video);
            await _uow.SaveChangesAsync();
        }

        private static VideoDto MapToDto(Video video) => new()
        {
            Id = video.Id,
            Title = video.Title,
            Description = video.Description,
            Url = video.Url,
            Order = video.Order,
            IsFree = video.IsFree
        };
    }
}