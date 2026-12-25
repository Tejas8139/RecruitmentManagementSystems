using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace RMS.Application.DTOs.Candidate
{
    public class UpdateCandidateRequest
    {
        [Key]
        [Required]
        public Guid Id { get; set; }
        [Required]
        public string FirstName { get; set; } = string.Empty;
        [Required]
        public string LastName { get; set; } = string.Empty;
        [Required]
        public string Email { get; set; } = string.Empty;
        [Required]
        public string? PhoneNumber { get; set; }
        [Required]
        public decimal ExperienceYears { get; set; }
        public string? CurrentLocation { get; set; }
    }
}
