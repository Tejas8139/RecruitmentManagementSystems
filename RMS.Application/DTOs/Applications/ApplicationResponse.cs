using RMS.Domain.Enum;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;
using RMS.Domain.Entities;
namespace RMS.Application.DTOs.Applications
{
    public class ApplicationResponse
    {
        [Required]
        public Guid Id { get; set; }
        //[Required]
        //public Guid CandidateId { get; set; }
        [Required]
        public Guid JobId { get; set; }
        [Required]
        public ApplicationStatus? Status { get; set; }
        [Required]
        public DateTimeOffset AppliedAt { get; set; }

        /// <summary>
        /// Gets or sets the candidate associated with the application.
        /// </summary>
        public Guid CandidateId { get; set; }
    }
}
