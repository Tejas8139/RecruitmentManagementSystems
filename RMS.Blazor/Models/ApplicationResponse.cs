namespace RMS.Blazor.Models;

public class ApplicationResponse
{
    public Guid Id { get; set; }

    public Guid CandidateId { get; set; }

    public Guid JobId { get; set; }

    public ApplicationStatus Status { get; set; }

    public DateTimeOffset AppliedAt { get; set; }
}

public enum ApplicationStatus
{
    Applied = 0,
    UnderReview = 1,
    Shortlisted = 2,
    InterviewScheduled = 3,
    Selected = 4,
    Rejected = 5
}