using System;
using System.Collections.Generic;
using System.Text;

namespace Talemy.Application.DTOs.Videos
{
    public class UpdateVideoDto
    {
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string Url { get; set; } = string.Empty;
        public int Order { get; set; }
        public bool IsFree { get; set; }
    }
}
