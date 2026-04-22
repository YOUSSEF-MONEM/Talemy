using System;
using System.Collections.Generic;
using System.Text;
using Talemy.Application.DTOs.Tracks;

namespace Talemy.Application.InterfacesServices
{
    public interface IProfessionalTrackService
    {
        /// <summary>جلب كل المسارات النشطة</summary>
        Task<IReadOnlyList<ProfessionalTrackDto>> GetActiveTracksAsync(
            int page = 1, int pageSize = 20);

        /// <summary>جلب مسار بالتفاصيل والكورسات</summary>
        Task<ProfessionalTrackDetailsDto> GetTrackDetailsAsync(int trackId);

        /// <summary>إنشاء مسار جديد — للأدمن</summary>
        Task<ProfessionalTrackDto> CreateTrackAsync(CreateProfessionalTrackDto dto);

        /// <summary>تعديل مسار — للأدمن</summary>
        Task UpdateTrackAsync(int trackId, UpdateProfessionalTrackDto dto);

        /// <summary>إضافة كورس للمسار بترتيب معين — للأدمن</summary>
        Task AddCourseToTrackAsync(int trackId, AddCourseToTrackDto dto);

        /// <summary>إزالة كورس من المسار — للأدمن</summary>
        Task RemoveCourseFromTrackAsync(int trackId, int courseId);

        /// <summary>تغيير ترتيب كورس في المسار — للأدمن</summary>
        Task MoveCourseInTrackAsync(int trackId, MoveCourseInTrackDto dto);

        /// <summary>تفعيل مسار — للأدمن</summary>
        Task ActivateTrackAsync(int trackId);

        /// <summary>إيقاف مسار — للأدمن</summary>
        Task DeactivateTrackAsync(int trackId);
    }
}
