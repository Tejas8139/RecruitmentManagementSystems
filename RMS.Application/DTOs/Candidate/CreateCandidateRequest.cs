using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace RMS.Application.DTOs.Candidate
{
    public class CreateCandidateRequest
    {

        [Required, MaxLength(100)]
        public string FirstName { get; set; } = string.Empty;
        [Required, MaxLength(100)]
        public string LastName { get; set; } = string.Empty;
        [Required, EmailAddress, MaxLength(256)]
        public string Email { get; set; } = string.Empty;
        [Required]
        public string? PhoneNumber { get; set; }
        [Range(0, 60)]
        public decimal ExperienceYears { get; set; }
        public string? CurrentLocation { get; set; }
    }
}
