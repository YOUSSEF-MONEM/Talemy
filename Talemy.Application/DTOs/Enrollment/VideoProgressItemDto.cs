using System;
using System.Collections.Generic;
using System.Text;

namespace Talemy.Application.DTOs.Enrollment
{
    public class VideoProgressItemDto
    {
        public int VideoId { get; set; }
        public string Title { get; set; } = string.Empty;
        public int Order { get; set; }
        public bool IsFree { get; set; }
        public bool IsCompleted { get; set; }
        public DateTime? WatchedAt { get; set; }
    }
}
