using FileStoreApi.Services.Interfaces;

namespace FileStoreApi.Services
{
    public class FileStore : IFileStore
    {
        public Task<object> DownloadAsync(Guid id)
        {
            throw new NotImplementedException();
        }

        public Task<object> UploadAsync(IFormFile formFile)
        {
            throw new NotImplementedException();
        }
    }
}
