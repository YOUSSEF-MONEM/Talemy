using System;
using System.Collections.Generic;
using System.Text;

namespace Talemy.Application.DTOs.Tracks
{
    public class TrackCourseDto
    {
        public int CourseId { get; set; }
        public string Title { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public bool IsFree { get; set; }
        public int Order { get; set; }
    }
}
