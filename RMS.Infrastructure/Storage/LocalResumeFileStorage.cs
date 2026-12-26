using RMS.Application.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace RMS.Infrastructure.Storage
{
    public class LocalResumeFileStorage : IResumeFileStorage
    {
        private readonly string _storageFolder;

        public LocalResumeFileStorage()
        {
            _storageFolder = Path.Combine(
                AppContext.BaseDirectory,
                "ResumeStorage");

            Directory.CreateDirectory(_storageFolder);
        }

        public async Task<string> SaveAsync(Stream content)
        {
            var storageKey = $"{Guid.NewGuid():N}.pdf";

            var filePath = Path.Combine(
                _storageFolder,
                storageKey);

            await using var fileStream = new FileStream(
                filePath,
                FileMode.CreateNew,
                FileAccess.Write);

            await content.CopyToAsync(fileStream);

            return storageKey;
        }

        public Task<Stream> OpenReadAsync(string storageKey)
        {
            var fileName = Path.GetFileName(storageKey);

            if (fileName != storageKey ||
                !Guid.TryParseExact(
                    Path.GetFileNameWithoutExtension(fileName),
                    "N",
                    out _) ||
                !fileName.EndsWith(".pdf", StringComparison.OrdinalIgnoreCase))
            {
                throw new ArgumentException("Invalid storage key.");
            }

            var filePath = Path.Combine(_storageFolder, fileName);

            Stream stream = File.OpenRead(filePath);

            return Task.FromResult(stream);
        }

        public Task DeleteAsync(string storageKey)
        {
            var fileName = Path.GetFileName(storageKey);

            if (fileName != storageKey ||
                !Guid.TryParseExact(
                    Path.GetFileNameWithoutExtension(fileName),
                    "N",
                    out _) ||
                !fileName.EndsWith(".pdf", StringComparison.OrdinalIgnoreCase))
            {
                throw new ArgumentException("Invalid storage key.");
            }

            var filePath = Path.Combine(_storageFolder, fileName);

            if (File.Exists(filePath))
                File.Delete(filePath);

            return Task.CompletedTask;
        }
    }
}
