// EnrollmentService.cs
using Talemy.Application.DTOs.Enrollment;
using Talemy.Application.InterfacesServices;
using Talemy.Core;
using Talemy.Core.Entities;
using Talemy.Core.Exceptions;

namespace Talemy.Application.Services
{
    public class EnrollmentService(IUnitOfWork _uow) : IEnrollmentService
    {
        /// <summary>جلب كل اشتراكات الطالب</summary>
        public async Task<IReadOnlyList<EnrollmentDto>> GetMyEnrollmentsAsync(int studentId)
        {
            var enrollments = await _uow.Enrollments
                .GetByStudentWithCoursesAsync(studentId);

            return enrollments.Select(MapToDto).ToList();
        }

        /// <summary>جلب تفاصيل اشتراك معين مع تقدم الفيديوهات</summary>
        public async Task<EnrollmentDetailsDto> GetEnrollmentDetailsAsync(
            int studentId, int courseId)
        {
            var enrollment = await _uow.Enrollments
                .GetByStudentAndCourseAsync(studentId, courseId)
                ?? throw new NotFoundException("الطالب غير مشترك في هذا الكورس");

            var full = await _uow.Enrollments.GetWithProgressAsync(enrollment.Id)
                ?? throw new NotFoundException("Enrollment", enrollment.Id);

            return MapToDetailsDto(full);
        }

        /// <summary>اشتراك في كورس مجاني</summary>
        public async Task<EnrollmentDto> EnrollFreeAsync(int studentId, int courseId)
        {
            var course = await _uow.Courses.GetByIdAsync(courseId)
                ?? throw new NotFoundException("Course", courseId);

            if (!course.IsFree)
                throw new BadRequestException("هذا الكورس مدفوع، يرجى إتمام عملية الدفع أولاً");

            if (!course.IsPublished)
                throw new BadRequestException("هذا الكورس غير متاح حالياً");

            if (await _uow.Enrollments.IsEnrolledAsync(studentId, courseId))
                throw new BadRequestException("أنت مشترك في هذا الكورس بالفعل");

            var enrollment = Enrollment.Create(studentId, courseId);
            await _uow.Enrollments.AddAsync(enrollment);
            await _uow.SaveChangesAsync();

            // جلب الكورس مع التفاصيل للـ Dto
            var full = await _uow.Enrollments
                .GetByStudentAndCourseAsync(studentId, courseId);

            return MapToDto(full!);
        }

        /// <summary>اشتراك في كورس مدفوع بعد الدفع</summary>
        ///     // ✅ internal — مش في الـ Interface — بس الـ PaymentService يقدر يكلمها
        internal async Task<EnrollmentDto> EnrollPaidAsync(int studentId, int courseId) // problem 
        {
            var course = await _uow.Courses.GetByIdAsync(courseId)
                ?? throw new NotFoundException("Course", courseId);

            if (course.IsFree)
                throw new BadRequestException("هذا الكورس مجاني، استخدم الاشتراك المجاني");

            if (!course.IsPublished)
                throw new BadRequestException("هذا الكورس غير متاح حالياً");

            if (await _uow.Enrollments.IsEnrolledAsync(studentId, courseId))
                throw new BadRequestException("أنت مشترك في هذا الكورس بالفعل");

            var enrollment = Enrollment.Create(studentId, courseId);
            await _uow.Enrollments.AddAsync(enrollment);
            await _uow.SaveChangesAsync();

            var full = await _uow.Enrollments
                .GetByStudentAndCourseAsync(studentId, courseId);

            return MapToDto(full!);
        }

        /// <summary>تسجيل إتمام مشاهدة فيديو</summary>
        public async Task MarkVideoCompletedAsync(int studentId, int courseId, int videoId)
        {
            // التحقق من الاشتراك
            var enrollment = await _uow.Enrollments
                .GetByStudentAndCourseAsync(studentId, courseId)
                ?? throw new NotFoundException("الطالب غير مشترك في هذا الكورس");

            // التحقق من إن الفيديو تابع للكورس
            var video = await _uow.Videos.GetByIdAsync(videoId)
                ?? throw new NotFoundException("Video", videoId);

            if (video.CourseId != courseId)
                throw new BadRequestException("هذا الفيديو لا ينتمي لهذا الكورس");

            // جلب الـ Progress الموجود أو إنشاء واحد جديد
            var progress = await _uow.VideoProgresses
                .GetByEnrollmentAndVideoAsync(enrollment.Id, videoId);

            if (progress is null)
            {
                progress = VideoProgress.Create(enrollment.Id, videoId);
                await _uow.VideoProgresses.AddAsync(progress);
            }

            progress.MarkAsCompleted();
            await _uow.SaveChangesAsync();
        }

        // ══ Mappers ════════════════════════════════════════

        private static EnrollmentDto MapToDto(Enrollment e)
        {
            var total = e.Course.Videos.Count;
            var completed = e.VideoProgresses.Count(vp => vp.IsCompleted);
            var percent = total == 0
                ? 0
                : Math.Round((decimal)completed / total * 100, 1);

            return new EnrollmentDto
            {
                EnrollmentId = e.Id,
                CourseId = e.CourseId,
                CourseTitle = e.Course.Title,
                CourseImageUrl = e.Course.ImageUrl,
                CoursePrice = e.Course.Price,
                IsFree = e.Course.IsFree,
                EnrolledAt = e.EnrolledAt,
                TotalVideos = total,
                CompletedVideos = completed,
                ProgressPercentage = percent
            };
        }

        private static EnrollmentDetailsDto MapToDetailsDto(Enrollment e)
        {
            var total = e.Course.Videos.Count;
            var completed = e.VideoProgresses.Count(vp => vp.IsCompleted);
            var percent = total == 0
                ? 0
                : Math.Round((decimal)completed / total * 100, 1);

            return new EnrollmentDetailsDto
            {
                EnrollmentId = e.Id,
                CourseId = e.CourseId,
                CourseTitle = e.Course.Title,
                CourseImageUrl = e.Course.ImageUrl,
                CoursePrice = e.Course.Price,
                IsFree = e.Course.IsFree,
                EnrolledAt = e.EnrolledAt,
                TotalVideos = total,
                CompletedVideos = completed,
                ProgressPercentage = percent,
                Videos = e.Course.Videos
                    .OrderBy(v => v.Order)
                    .Select(v =>
                    {
                        var vp = e.VideoProgresses
                            .FirstOrDefault(x => x.VideoId == v.Id);
                        return new VideoProgressItemDto
                        {
                            VideoId = v.Id,
                            Title = v.Title,
                            Order = v.Order,
                            IsFree = v.IsFree,
                            IsCompleted = vp?.IsCompleted ?? false,
                            WatchedAt = vp?.WatchedAt
                        };
                    }).ToList()
            };
        }
    }
}