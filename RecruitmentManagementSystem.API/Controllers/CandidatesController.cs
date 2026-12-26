using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using RMS.Application.DTOs.Candidate;
using RMS.Application.Interfaces;

namespace RecruitmentManagementSystem.API.Controllers
{
    public class CandidatesController : CustomControllerBase
    {
        private readonly ICandidateService _candidateService;

        public CandidatesController(ICandidateService candidateService)
        {
            _candidateService = candidateService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllCandidates()
        {
            var candidates = await _candidateService.GetAllCandidatesAsync();
            return Ok(candidates);
        }

        [HttpGet("{candidateId}")]
        public async Task<IActionResult> GetCandidateById(Guid candidateId)
        {
            var candidate = await _candidateService.GetCandidateByIdAsync(candidateId);
            if (candidate == null)
                return NotFound($"Candidate with ID {candidateId} not found.");
            return Ok(candidate);
        }

        [HttpPost]
        public async Task<IActionResult> CreateCandidate([FromBody] CreateCandidateRequest request)
        {
            var candidate = await _candidateService.CreateCandidateAsync(request);
            
            return CreatedAtAction(nameof(GetCandidateById), new { candidateId = candidate.Id }, candidate);
        }

        [HttpPut("{candidateId}")]
        public async Task<IActionResult> UpdateCandidate(Guid candidateId, [FromBody] UpdateCandidateRequest request)
        {
            var candidate = await _candidateService.UpdateCandidateAsync(candidateId, request);
            if (candidate == null)
                return NotFound($"Candidate with ID {candidateId} not found.");

            return Ok(candidate);
        }
    }
}
