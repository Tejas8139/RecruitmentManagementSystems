using RMS.Domain.Enum;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace RMS.Application.DTOs.Applications
{
    public class ApplyJobRequest
    {

        [Required]
        public Guid CandidateId { get; set; }
        [Required]
        public Guid JobId { get; set; }

    }
}
