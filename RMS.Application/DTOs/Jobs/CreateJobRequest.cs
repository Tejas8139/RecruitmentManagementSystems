using RMS.Domain.Enum;
using System;
using System.Collections.Generic;
using System.Text;

namespace RMS.Application.DTOs.Jobs
{
    public class CreateJobRequest
    {
        public string Title { get; private set; } = string.Empty;

        public string Description { get; private set; } = string.Empty;

        public Guid DepartmentId { get; private set; }

        public string Location { get; private set; } = string.Empty;

        public int MinimumExperience { get; private set; }

        public int MaximumExperience { get; private set; }

        public JobStatus Status { get; set; } = JobStatus.Open;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
