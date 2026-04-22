using System;
using System.Collections.Generic;
using System.Text;

namespace Talemy.Application.DTOs.Tracks
{
    public class ProfessionalTrackDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string? Description { get; set; }
        public string? ImageUrl { get; set; }
        public bool IsActive { get; set; }
        public int CourseCount { get; set; }
    }
}
