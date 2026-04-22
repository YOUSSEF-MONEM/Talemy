using System;
using System.Collections.Generic;
using System.Text;

namespace Talemy.Application.DTOs.Guardian
{
    public class StudentSummaryDto
    {
        public int StudentId { get; set; }
        public string FullName { get; set; } = string.Empty;
        public int Age { get; set; }
        public DateTime AddedAt { get; set; }
    }
}
