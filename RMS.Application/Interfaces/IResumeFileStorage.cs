using System;
using System.Collections.Generic;
using System.Text;

namespace RMS.Application.Interfaces
{
    public interface IResumeFileStorage
    {
        Task<string> SaveAsync(Stream content);

        Task<Stream> OpenReadAsync(string storageKey);

        Task DeleteAsync(string storageKey);
    }
}
