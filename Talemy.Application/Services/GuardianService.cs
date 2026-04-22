// GuardianService.cs
using Talemy.Application.DTOs.Guardian;
using Talemy.Application.InterfacesServices;
using Talemy.Core;
using Talemy.Core.Entities;
using Talemy.Core.Enums;
using Talemy.Core.Exceptions;

namespace Talemy.Application.Services
{
    public class GuardianService(IUnitOfWork _uow) : IGuardianService
    {
        /// <summary>جلب كل الطلاب التابعين للـ Guardian</summary>
        public async Task<IReadOnlyList<StudentSummaryDto>> GetMyStudentsAsync(int guardianId)
        {
            var relations = await _uow.Guardians.GetStudentsAsync(guardianId);

            return relations.Select(gs => new StudentSummaryDto
            {
                StudentId = gs.StudentId,
                FullName = gs.Student.FullName,
                Age = gs.Student.Age,
                AddedAt = gs.CreatedAt
            }).ToList();
        }

        /// <summary>جلب نظرة عامة على طالب معين — كورساته وتقدمه</summary>
        public async Task<StudentOverviewDto> GetStudentOverviewAsync(
            int guardianId, int studentId)
        {
            await EnsureGuardianOfAsync(guardianId, studentId);

            var student = await _uow.Users.GetByIdAsync(studentId)
                ?? throw new NotFoundException("Student", studentId);

            var enrollments = await _uow.Enrollments
                .GetByStudentWithCoursesAsync(studentId);

            var courses = enrollments.Select(e => BuildCourseProgressDto(e)).ToList();

            return new StudentOverviewDto
            {
                StudentId = student.Id,
                FullName = student.FullName,
                Age = student.Age,
                TotalEnrollments = enrollments.Count,
                Courses = courses
            };
        }

        /// <summary>جلب تفاصيل تقدم طالب في كورس معين</summary>
        public async Task<StudentCourseProgressDto> GetStudentCourseProgressAsync(
            int guardianId, int studentId, int courseId)
        {
            await EnsureGuardianOfAsync(guardianId, studentId);

            var enrollment = await _uow.Enrollments
                .GetByStudentAndCourseAsync(studentId, courseId)
                ?? throw new NotFoundException("الطالب غير مشترك في هذا الكورس");

            var fullEnrollment = await _uow.Enrollments
                .GetWithProgressAsync(enrollment.Id)
                ?? throw new NotFoundException("Enrollment", enrollment.Id);

            return BuildCourseProgressDto(fullEnrollment);
        }

        /// <summary>إضافة طالب للـ Guardian — بواسطة الأدمن</summary>
        public async Task AddStudentAsync(int guardianId, AddStudentToGuardianDto dto)
        {
            // التحقق من إن الـ Guardian موجود وعنده Role صح
            var guardian = await _uow.Users.GetUserWithDetailsAsync(guardianId)
                ?? throw new NotFoundException("Guardian", guardianId);

            if (!guardian.MyRoles.Any(r => r.Role == Roles.Guardian))
                throw new BadRequestException("هذا المستخدم ليس واصياً");

            // التحقق من إن الطالب موجود
            var student = await _uow.Users.GetByIdAsync(dto.StudentId)
                ?? throw new NotFoundException("Student", dto.StudentId);

            // التحقق من إن العلاقة مش موجودة
            if (await _uow.Guardians.RelationExistsAsync(guardianId, dto.StudentId))
                throw new BadRequestException("هذا الطالب مضاف بالفعل");

            var relation = GuardianStudent.Create(guardianId, dto.StudentId);
            await _uow.Guardians.AddStudentAsync(relation);
            await _uow.SaveChangesAsync();
        }

        /// <summary>إزالة طالب من الـ Guardian — بواسطة الأدمن</summary>
        public async Task RemoveStudentAsync(int guardianId, int studentId)
        {
            if (!await _uow.Guardians.RelationExistsAsync(guardianId, studentId))
                throw new NotFoundException("هذا الطالب غير مرتبط بهذا الواصي");

            await _uow.Guardians.RemoveStudentAsync(guardianId, studentId);
            await _uow.SaveChangesAsync();
        }

        // ══ Private Helpers ════════════════════════════════

        /// <summary>التحقق من إن الـ Guardian مسؤول عن الطالب — وإلا throw Forbidden</summary>
        private async Task EnsureGuardianOfAsync(int guardianId, int studentId)
        {
            if (!await _uow.Guardians.IsGuardianOfAsync(guardianId, studentId))
                throw new ForbiddenException("ليس لديك صلاحية متابعة هذا الطالب");
        }

        private static StudentCourseProgressDto BuildCourseProgressDto(Enrollment enrollment)
        {
            var totalVideos = enrollment.Course.Videos.Count;
            var completedVideos = enrollment.VideoProgresses.Count(vp => vp.IsCompleted);
            var percentage = totalVideos == 0
                ? 0
                : Math.Round((decimal)completedVideos / totalVideos * 100, 1);

            return new StudentCourseProgressDto
            {
                CourseId = enrollment.CourseId,
                CourseTitle = enrollment.Course.Title,
                CourseImageUrl = enrollment.Course.ImageUrl,
                TotalVideos = totalVideos,
                CompletedVideos = completedVideos,
                ProgressPercentage = percentage,
                EnrolledAt = enrollment.EnrolledAt,
                Videos = enrollment.VideoProgresses
                    .OrderBy(vp => vp.Video.Order)
                    .Select(vp => new VideoProgressDto
                    {
                        VideoId = vp.VideoId,
                        VideoTitle = vp.Video.Title,
                        Order = vp.Video.Order,
                        IsCompleted = vp.IsCompleted,
                        WatchedAt = vp.WatchedAt
                    }).ToList()
            };
        }
    }
}