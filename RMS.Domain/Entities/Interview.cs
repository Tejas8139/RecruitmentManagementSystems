//Id Guid	Primary key
//JobApplicationId	Guid	Foreign key
//ScheduledAt	DateTimeOffset	Interview date and time
//DurationMinutes	int	Interview duration
//InterviewType	InterviewType	Online / InPerson
//MeetingLink	string?	Optional meeting URL
//Status	InterviewStatus	Scheduled / Completed / Cancelled
//Feedback	string?	Optional feedback


using Microsoft.EntityFrameworkCore;
using RMS.Domain.Enum;
using System.ComponentModel.DataAnnotations;

namespace RMS.Domain.Entities
{ 
    public class Interview
    {
        [Key]
        public Guid Id { get; set; }
        [Required]
        public Guid JobApplicationId { get; set; }
        [Required]
        public DateTimeOffset ScheduledAt { get; set; }
        [Required]
        public int DurationMinutes { get; set; }
        [Required]
        public InterviewType InterviewType { get; set; }
        public string? MeetingLink { get; set; }
        [Required]
        public InterviewStatus Status { get; set; } = InterviewStatus.Scheduled;
        public string? Feedback { get; set; }

        public JobApplication? JobApplication { get; set; }
    }
}
