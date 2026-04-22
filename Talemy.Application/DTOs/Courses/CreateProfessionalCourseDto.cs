using System;
using System.Collections.Generic;
using System.Text;

namespace Talemy.Application.DTOs.Courses
{
    public class CreateProfessionalCourseDto
    {
        public string Title { get; set; } = string.Empty;
        public string? Description { get; set; }
        public string? ImageUrl { get; set; }
        public decimal Price { get; set; }
    }
}
