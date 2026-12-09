using FileStoreApi.Models;
using FileStoreApi.Services.Interfaces;

namespace FileStoreApi.Services
{
    public class FileStore : IFileStore
    {
        private readonly FilestoreContext _context;
        private readonly MemoryStream _memoryStream;

        public FileStore(FilestoreContext context, MemoryStream memoryStream)
        {
            _context = context;
            _memoryStream = memoryStream;
        }
        public async Task<object> DownloadAsync(Guid id)
        {
            try
            {
                var file = await _context.Files.FindAsync(id);
                if (file is null) return new { message = "Nincs ilyen file!" };
                return file;
            }
            catch (Exception ex)
            {
                return new { message = ex.Message };
            }
        }

        public async Task<object> UploadAsync(IFormFile formFile)
        {
            try
            {
                if (formFile != null || formFile.Length != 0)
                {
                    await formFile.CopyToAsync(_memoryStream);
                    var file = new Models.File
                    {
                        Id = Guid.NewGuid(),
                        FileData = _memoryStream.ToArray(),
                        FileName = formFile.FileName,
                        ContentType = formFile.ContentType,
                        RegTime = DateTime.Now
                    };
                    await _context.Files.AddAsync(file);
                    await _context.SaveChangesAsync();
                    return new { message = "Sikeres felvétel!" };
                }
                return new { message = "Nincs vagy üres a fájl!" };
            }
            catch (Exception ex)
            {
                return new { message = ex.Message };
            }
        }
    }
}
