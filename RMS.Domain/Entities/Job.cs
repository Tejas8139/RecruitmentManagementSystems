using RMS.Domain.Enum;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace RMS.Domain.Entities
{
    public class Job
    {
        public Guid Id { get;  set; }
        [Required, MaxLength(150)]
        public string Title { get;  set; } = string.Empty;
        [Required]
        public string Description { get;  set; } = string.Empty;

        public Guid DepartmentId { get;  set; }

        public string Location { get;  set; } = string.Empty;

        public int MinimumExperience { get;  set; }

        public int MaximumExperience { get;  set; }

        public JobStatus Status { get;  set; } 

        public DateTime CreatedAt { get; set; } 

        public Department? Department { get; set; }

    }
}
