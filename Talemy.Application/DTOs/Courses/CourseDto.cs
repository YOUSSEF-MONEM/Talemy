using System;
using System.Collections.Generic;
using System.Text;

namespace Talemy.Application.DTOs.Courses
{
    public class CourseDto
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string? Description { get; set; }
        public string? ImageUrl { get; set; }
        public decimal Price { get; set; }
        public bool IsFree { get; set; }
        public bool IsPublished { get; set; }
        public string? Stage { get; set; }
        public int? YearNumber { get; set; }
        public string? Term { get; set; }
        public string InstructorName { get; set; } = string.Empty;
        public int VideoCount { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
