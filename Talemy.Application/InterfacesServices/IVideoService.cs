using System;
using System.Collections.Generic;
using System.Text;
using Talemy.Application.DTOs.Videos;

namespace Talemy.Application.InterfacesServices
{
    public interface IVideoService
    {
        /// <summary>جلب كل فيديوهات كورس مرتبة</summary>
        Task<IReadOnlyList<VideoDto>> GetCourseVideosAsync(int courseId);

        /// <summary>إضافة فيديو لكورس — للمدرس</summary>
        Task<VideoDto> AddVideoAsync(int courseId, int instructorId, CreateVideoDto dto);

        /// <summary>تعديل فيديو — للمدرس</summary>
        Task UpdateVideoAsync(int videoId, int instructorId, UpdateVideoDto dto);

        /// <summary>حذف فيديو — للمدرس أو الأدمن</summary>
        Task DeleteVideoAsync(int videoId, int requesterId);
    }
}
