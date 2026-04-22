using System;
using System.Collections.Generic;
using System.Text;

namespace Talemy.Application.DTOs.Guardian
{
    public class StudentCourseProgressDto
    {
        public int CourseId { get; set; }
        public string CourseTitle { get; set; } = string.Empty;
        public string? CourseImageUrl { get; set; }
        public int TotalVideos { get; set; }
        public int CompletedVideos { get; set; }
        public decimal ProgressPercentage { get; set; }
        public DateTime EnrolledAt { get; set; }
        public List<VideoProgressDto> Videos { get; set; } = [];
    }
}
