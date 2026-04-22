// IGuardianRepository.cs
using Talemy.Core.Entities;

namespace Talemy.Core.IRepositories
{
    public interface IGuardianRepository
    {
        /// <summary>جلب كل الطلاب التابعين للـ Guardian</summary>
        Task<IReadOnlyList<GuardianStudent>> GetStudentsAsync(int guardianId);

        /// <summary>التحقق من إن الـ Guardian مسؤول عن الطالب ده</summary>
        Task<bool> IsGuardianOfAsync(int guardianId, int studentId);

        /// <summary>إضافة طالب للـ Guardian</summary>
        Task AddStudentAsync(GuardianStudent guardianStudent);

        /// <summary>إزالة طالب من الـ Guardian</summary>
        Task RemoveStudentAsync(int guardianId, int studentId);

        /// <summary>التحقق من وجود العلاقة بالفعل</summary>
        Task<bool> RelationExistsAsync(int guardianId, int studentId);
    }
}