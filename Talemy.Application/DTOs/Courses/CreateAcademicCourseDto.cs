using System;
using System.Collections.Generic;
using System.Text;
using Talemy.Core.Enums;

namespace Talemy.Application.DTOs.Courses
{
    public class CreateAcademicCourseDto
    {
        public string Title { get; set; } = string.Empty;
        public string? Description { get; set; }
        public string? ImageUrl { get; set; }
        public decimal Price { get; set; }
        public EducationalStageName Stage { get; set; }
        public int? YearNumber { get; set; }
        public TermNumber? Term { get; set; }
    }

}
