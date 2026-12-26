using RMS.Domain.Entities;
using RMS.Domain.Enum;
using System.ComponentModel.DataAnnotations;
using System.Net.NetworkInformation;
namespace RMS.Domain.Entities
{
    public class JobApplication
    {
        [Required]
        public Guid Id { get; set; }
        [Required]
        public Guid CandidateId { get; set; }
        [Required]
        public Guid JobId { get; set; }
        [Required]
        public ApplicationStatus? Status { get; set; } 
        [Required]
        public DateTimeOffset AppliedAt { get; set; } = DateTimeOffset.UtcNow;
        public Candidate Candidate { get; set; } = null!;

        public Job Job { get; set; } = null!;
    }       
}
