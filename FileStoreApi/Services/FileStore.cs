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

        public async Task<object> GetAllAsync()
        {
            try
            {
                var files = await _context.Files
                    .Select(f => new
                    {
                        f.Id,
                        f.FileName,
                        f.ContentType,
                        f.RegTime
                    })
                    .ToListAsync();

                return files;
            }
            catch (Exception ex)
            {
                return new { message = ex.Message };
            }
        }

        public async Task<object> UpdateAsync(Guid id, IFormFile formFile)
        {
            try
            {
                var file = await _context.Files.FindAsync(id);
                if (file is null) return new { message = "Nincs ilyen file!" };

                if (formFile != null && formFile.Length != 0)
                {
                    _memoryStream.SetLength(0); // Ürítjük a streamet, ha újrahasznosítva van
                    await formFile.CopyToAsync(_memoryStream);

                    file.FileData = _memoryStream.ToArray();
                    file.FileName = formFile.FileName;
                    file.ContentType = formFile.ContentType;
                    file.RegTime = DateTime.Now;

                    _context.Files.Update(file);
                    await _context.SaveChangesAsync();

                    return new { message = "Sikeres módosítás!" };
                }

                return new { message = "Nincs vagy üres a fájl!" };
            }
            catch (Exception ex)
            {
                return new { message = ex.Message };
            }
        }

        public async Task<object> DeleteAsync(Guid id)
        {
            try
            {
                var file = await _context.Files.FindAsync(id);
                if (file is null) return new { message = "Nincs ilyen file!" };

                _context.Files.Remove(file);
                await _context.SaveChangesAsync();

                return new { message = "Sikeres törlés!" };
            }
            catch (Exception ex)
            {
                return new { message = ex.Message };
            }
        }
    }
}
