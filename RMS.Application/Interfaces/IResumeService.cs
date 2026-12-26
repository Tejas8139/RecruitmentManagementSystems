using RMS.Application.DTOs.Resumes;
using System;
using System.Collections.Generic;
using System.Text;

namespace RMS.Application.Interfaces
{
    public interface IResumeService
    {
        Task<ResumeResponse> UploadResumeAsync( Guid jobApplicationId,string fileName, Stream content);

        Task<(Stream Content, string FileName)?> DownloadResumeAsync(Guid resumeId);
    }
}
