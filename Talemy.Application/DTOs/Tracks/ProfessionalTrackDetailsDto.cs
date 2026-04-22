using System;
using System.Collections.Generic;
using System.Text;

namespace Talemy.Application.DTOs.Tracks
{
    public class ProfessionalTrackDetailsDto : ProfessionalTrackDto
    {
        public IReadOnlyList<TrackCourseDto> Courses { get; set; } = [];
    }
}
