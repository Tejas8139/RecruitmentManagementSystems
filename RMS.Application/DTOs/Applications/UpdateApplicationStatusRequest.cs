using RMS.Domain.Enum;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace RMS.Application.DTOs.Applications
{
    public class UpdateApplicationStatusRequest
    {
        [Required]
        public Guid? CandidateId { get; set; }
        [Required]
        public Guid? JobId { get; set; }
        [Required]
        public ApplicationStatus? Status { get; set; }
        [Required]
        public DateTimeOffset AppliedAt { get; set; }

        public Guid ApplicationId { get; set; }

        
    }
}
