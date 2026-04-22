using System;
using System.Collections.Generic;
using System.Text;

namespace Talemy.Application.DTOs.Enrollment
{
    public class EnrollmentDetailsDto : EnrollmentDto
    {
        public List<VideoProgressItemDto> Videos { get; set; } = [];
    }
}
