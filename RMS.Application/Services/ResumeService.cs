using RMS.Application.DTOs.Resumes;
using RMS.Application.Interfaces;
using RMS.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace RMS.Application.Services
{
    public class ResumeService : IResumeService
    {
        private readonly IResumeRepository _resumeRepository;
        private readonly IJobApplicationRepository _applicationRepository;
        private readonly IResumeFileStorage _fileStorage;

        public ResumeService(
            IResumeRepository resumeRepository,
            IJobApplicationRepository applicationRepository,
            IResumeFileStorage fileStorage)
        {
            _resumeRepository = resumeRepository;
            _applicationRepository = applicationRepository;
            _fileStorage = fileStorage;
        }

        public async Task<ResumeResponse> UploadResumeAsync(
            Guid jobApplicationId,
            string fileName,
            Stream content)
        {
            if (jobApplicationId == Guid.Empty)
                throw new ArgumentException("Invalid application ID.");

            var application =
                await _applicationRepository.GetByIdAsync(jobApplicationId);

            if (application == null)
                throw new KeyNotFoundException("Job application not found.");

            if (await _resumeRepository.ExistsByJobApplicationIdAsync(
                jobApplicationId))
            {
                throw new InvalidOperationException(
                    "Resume already uploaded for this application.");
            }

            if (string.IsNullOrWhiteSpace(fileName) ||
                !string.Equals(
                    Path.GetExtension(fileName),
                    ".pdf",
                    StringComparison.OrdinalIgnoreCase))
            {
                throw new ArgumentException("Only PDF files are allowed.");
            }

            if (!content.CanRead)
                throw new ArgumentException("Invalid file stream.");

            var safeFileName = Path.GetFileName(fileName);

            var storageKey = await _fileStorage.SaveAsync(content);

            try
            {
                var resume = new Resume(
                    jobApplicationId,
                    safeFileName,
                    storageKey);

                await _resumeRepository.AddAsync(resume);

                return new ResumeResponse
                {
                    Id = resume.Id,
                    JobApplicationId = resume.JobApplicationId,
                    FileName = resume.FileName,
                    UploadedAtUtc = resume.UploadedAtUtc
                };
            }
            catch
            {
                await _fileStorage.DeleteAsync(storageKey);
                throw;
            }
        }

        public async Task<(Stream Content, string FileName)?>
            DownloadResumeAsync(Guid resumeId)
        {
            var resume = await _resumeRepository.GetByIdAsync(resumeId);

            if (resume == null)
                return null;

            var stream = await _fileStorage.OpenReadAsync(
                resume.StorageKey);

            return (stream, resume.FileName);
        }
    }
}
