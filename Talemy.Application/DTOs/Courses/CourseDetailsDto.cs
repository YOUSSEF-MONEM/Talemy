using System;
using System.Collections.Generic;
using System.Text;
using Talemy.Application.DTOs.Videos;

namespace Talemy.Application.DTOs.Courses
{
    public class CourseDetailsDto : CourseDto
    {
        public IReadOnlyList<VideoDto> Videos { get; set; } = [];
    }
}
