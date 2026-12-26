using System;
using System.Collections.Generic;
using System.Text;

namespace RMS.Application.DTOs.Resumes
{
    public class ResumeResponse
    {
        public Guid Id { get; set; }

        public Guid JobApplicationId { get; set; }

        public string FileName { get; set; } = string.Empty;

        public DateTime UploadedAtUtc { get; set; }
    }
}
