namespace FileStoreApi.Services.Interfaces
{
    public interface IFileStore
    {
        Task<object> UploadAsync(IFormFile formFile);
        Task<object> DownloadAsync(Guid id);
    }
}
