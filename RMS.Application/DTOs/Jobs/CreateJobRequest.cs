using RMS.Domain.Enum;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace RMS.Application.DTOs.Jobs
{
    public class CreateJobRequest
    {
        [Required, MaxLength(150)]
        public string Title { get; set; } = string.Empty;

        [Required]
        public string Description { get; set; } = string.Empty;

        public Guid DepartmentId { get; set; }

        [Required]
        public string Location { get; set; } = string.Empty;

        [Range(0, 60)]
        public int MinimumExperience { get; set; }

        [Range(0, 60)]
        public int MaximumExperience { get; set; }
    }

}
