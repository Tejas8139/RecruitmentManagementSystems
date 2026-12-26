using RMS.Domain.Entities;
using RMS.Domain.Enum;
using System;
using System.Collections.Generic;
using System.Text;

namespace RMS.Application.DTOs.Interview
{
    public class InterviewResponse
    {
        public Guid Id { get; set; }
        public Guid JobApplicationId { get; set; }
        public DateTimeOffset ScheduledAt { get; set; }
        public int DurationMinutes { get; set; }
        public InterviewType InterviewType { get; set; }
        public string? MeetingLink { get; set; }
        public InterviewStatus Status { get; set; }
        public string? Feedback { get; set; }
    }
}
