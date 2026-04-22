using System;
using System.Collections.Generic;
using System.Text;

namespace Talemy.Application.DTOs.Guardian
{
    public class VideoProgressDto
    {
        public int VideoId { get; set; }
        public string VideoTitle { get; set; } = string.Empty;
        public int Order { get; set; }
        public bool IsCompleted { get; set; }
        public DateTime? WatchedAt { get; set; }
    }
}
