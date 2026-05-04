namespace SecureSoccerTournamentSystem.Services
{
    public class UploadService
    {
        private readonly IWebHostEnvironment _environment;
        private readonly string[] _allowedExtensions = { ".pdf", ".docx" };
        private const long MaxFileSize = 5 * 1024 * 1024;

        public UploadService(IWebHostEnvironment environment)
        {
            _environment = environment;
        }

        public async Task<(bool Success, string Message, string FileName, string FilePath)> SaveDocumentAsync(IFormFile file)
        {
            if (file == null || file.Length == 0)
            {
                return (false, "Please select a file.", string.Empty, string.Empty);
            }

            if (file.Length > MaxFileSize)
            {
                return (false, "File size must be 5 MB or less.", string.Empty, string.Empty);
            }

            string extension = Path.GetExtension(file.FileName).ToLowerInvariant();

            if (!_allowedExtensions.Contains(extension))
            {
                return (false, "Only PDF and DOCX files are allowed.", string.Empty, string.Empty);
            }

            string uploadsFolder = Path.Combine(_environment.WebRootPath, "uploads");

            if (!Directory.Exists(uploadsFolder))
            {
                Directory.CreateDirectory(uploadsFolder);
            }

            string safeFileName = $"{Guid.NewGuid()}{extension}";
            string fullPath = Path.Combine(uploadsFolder, safeFileName);

            using (var stream = new FileStream(fullPath, FileMode.Create))
            {
                await file.CopyToAsync(stream);
            }

            return (true, "Upload successful.", safeFileName, $"/uploads/{safeFileName}");
        }
    }
}