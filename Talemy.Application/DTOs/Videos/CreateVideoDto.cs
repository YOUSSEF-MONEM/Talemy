using System;
using System.Collections.Generic;
using System.Text;

namespace Talemy.Application.DTOs.Videos
{
    public class CreateVideoDto
    {
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string Url { get; set; } = string.Empty;
        public bool IsFree { get; set; }
    }
}
