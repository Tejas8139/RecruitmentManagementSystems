using RMS.Application.DTOs.Interview;
using RMS.Application.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace RMS.Application.Services
{
    public class InterviewService: IInterviewService
    {
        private readonly IInterviewRepository _interviewRepository;

        public InterviewService(IInterviewRepository interviewRepository)
        {
            _interviewRepository = interviewRepository;
        }

        public async Task<bool> CancelInterviewAsync(Guid interviewId)
        {
             var interview = await _interviewRepository.GetByIdAsync(interviewId);
            if (interview == null)
                return false;
            interview.Status = Domain.Enum.InterviewStatus.Cancelled;
            await _interviewRepository.UpdateAsync(interview);
            return true;
        }

        public async Task<bool> CompleteInterviewAsync(Guid interviewId)
        {
            var interview = await _interviewRepository.GetByIdAsync(interviewId);
            if (interview == null)
                return false;
            interview.Status = Domain.Enum.InterviewStatus.Completed;
            await _interviewRepository.UpdateAsync(interview);
            return true;
        } 

        public async Task<InterviewResponse?> GetInterviewByIdAsync(Guid interviewId)
        {
            var interview = await _interviewRepository.GetByIdAsync(interviewId);
            if (interview == null)
                return null;
            return new InterviewResponse
            {
                Id = interview.Id,
                JobApplicationId = interview.JobApplicationId,
                Status = interview.Status
            };
        }

        public async Task<IEnumerable<InterviewResponse>> GetInterviewsByJobApplicationIdAsync(Guid jobApplicationId)
        {
            var interviews = await _interviewRepository.GetByJobApplicationIdAsync(jobApplicationId);
            return interviews.Select(i => new InterviewResponse
            {
                Id = i.Id,
                JobApplicationId = i.JobApplicationId,
                Status = i.Status
            });
        }

        public async Task<InterviewResponse> ScheduleInterviewAsync(ScheduleInterviewRequest request)
        {
           var interview = new RMS.Domain.Entities.Interview
           {
               JobApplicationId = request.JobApplicationId,
               ScheduledAt = request.ScheduledAt,
               DurationMinutes = request.DurationMinutes,
               InterviewType = request.InterviewType,
               MeetingLink = request.MeetingLink,
               Status = RMS.Domain.Enum.InterviewStatus.Scheduled // Assuming you have a Status property
           };
            var createdInterview = await _interviewRepository.AddAsync(interview);
            return new InterviewResponse
            {
                Id = createdInterview.Id,
                JobApplicationId = createdInterview.JobApplicationId,
                Status = createdInterview.Status
            };
        }           
        

        public async Task<InterviewResponse?> UpdateInterviewAsync(Guid interviewId, UpdateInterviewRequest request)
        {
            var interview = await _interviewRepository.GetByIdAsync(interviewId);
            if (interview == null)
                return null;
            interview.ScheduledAt = request.ScheduledAt;
            interview.DurationMinutes = request.DurationMinutes;
            interview.InterviewType = request.InterviewType;
            interview.MeetingLink = request.MeetingLink;

            return new InterviewResponse
            {
                Id = interview.Id,
                JobApplicationId = interview.JobApplicationId,
                Status = interview.Status
            };
        }
    }
}
