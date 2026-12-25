using RMS.Application.DTOs.Interview;
using System;
using System.Collections.Generic;
using System.Text;

namespace RMS.Application.Interfaces
{
    public interface IInterviewService
    {
        Task<InterviewResponse> ScheduleInterviewAsync(ScheduleInterviewRequest request);

        Task<InterviewResponse?> UpdateInterviewAsync(Guid interviewId, UpdateInterviewRequest request);

        Task<InterviewResponse?> GetInterviewByIdAsync(Guid interviewId);

        Task<IEnumerable<InterviewResponse>> GetInterviewsByJobApplicationIdAsync(Guid jobApplicationId);

        Task<bool> CancelInterviewAsync(Guid interviewId);

        Task<bool> CompleteInterviewAsync(Guid interviewId);
    }
}
