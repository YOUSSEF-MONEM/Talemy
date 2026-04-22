using System;
using System.Collections.Generic;
using System.Text;

namespace Talemy.Application.DTOs.Enrollment
{
    public class EnrollmentDto
    {
        public int EnrollmentId { get; set; }
        public int CourseId { get; set; }
        public string CourseTitle { get; set; } = string.Empty;
        public string? CourseImageUrl { get; set; }
        public decimal CoursePrice { get; set; }
        public bool IsFree { get; set; }
        public DateTime EnrolledAt { get; set; }
        public int TotalVideos { get; set; }
        public int CompletedVideos { get; set; }
        public decimal ProgressPercentage { get; set; }
    }
}
