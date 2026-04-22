using System;
using System.Collections.Generic;
using System.Text;

namespace Talemy.Application.DTOs.Tracks
{
    public class CreateProfessionalTrackDto
    {
        public string Name { get; set; } = string.Empty;
        public string? Description { get; set; }
        public string? ImageUrl { get; set; }
    }
}
