using Microsoft.AspNetCore.Mvc;
using RMS.Application.DTOs.Interview;
using RMS.Application.Interfaces;

namespace RecruitmentManagementSystem.API.Controllers
{
    public class InterviewsController : CustomControllerBase
    {
     private readonly IInterviewService _interviewService;
        public InterviewsController(IInterviewService interviewService)
        {
            _interviewService = interviewService;
        }
        [HttpPatch("{interviewId}/cancel")]
        public async Task<IActionResult> CancelInterview(Guid interviewId)
        {
            var result = await _interviewService.CancelInterviewAsync(interviewId);
            if (!result)
            {
                return NotFound();
            }
            return NoContent();
        }
        [HttpPatch("{interviewId}/complete")]
        public async Task<IActionResult> CompleteInterview(Guid interviewId)
        {
            var result = await _interviewService.CompleteInterviewAsync(interviewId);
            if (!result)
            {
                return NotFound();
            }
            return NoContent();
        }

        [HttpPost]
        public async Task<IActionResult> ScheduleInterview([FromBody] ScheduleInterviewRequest request)
        {
            var interview = await _interviewService.ScheduleInterviewAsync(request);
            return CreatedAtAction(nameof(GetInterviewById), new { interviewId = interview.Id }, interview);
        }

        [HttpGet("{interviewId}")]
        public async Task<IActionResult> GetInterviewById(Guid interviewId)
        {
            var interview = await _interviewService.GetInterviewByIdAsync(interviewId);
            if (interview == null)
            {
                return NotFound();
            }
            return Ok(interview);
        }

        [HttpPatch]
        public async Task<IActionResult> UpdateInterview(Guid interviewId, [FromBody] UpdateInterviewRequest request)
        {
            var interview = await _interviewService.UpdateInterviewAsync(interviewId, request);
            if (interview == null)
            {
                return NotFound();
            }
            return Ok(interview);
        }

        [HttpGet("job-application/{jobApplicationId}")]
        public async Task<IActionResult> GetInterviewsByJobApplicationId(Guid jobApplicationId)
        {
            var interviews = await _interviewService.GetInterviewsByJobApplicationIdAsync(jobApplicationId);
            return Ok(interviews);
        }

    }
}
