using System;
using System.Collections.Generic;
using System.Text;

namespace Talemy.Application.DTOs.Guardian
{
    public class StudentOverviewDto
    {
        public int StudentId { get; set; }
        public string FullName { get; set; } = string.Empty;
        public int Age { get; set; }
        public int TotalEnrollments { get; set; }
        public List<StudentCourseProgressDto> Courses { get; set; } = [];
    }
}
