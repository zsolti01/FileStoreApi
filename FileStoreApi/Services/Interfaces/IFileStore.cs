namespace FileStoreApi.Services.Interfaces
{
    public interface IFileStore
    {
        Task<object> UploadAsync(IFormFile formFile);
        Task<object> DownloadAsync(Guid id);
        Task<object> GetAllAsync();
        Task<object> UpdateAsync(Guid id, IFormFile formFile);
        Task<object> DeleteAsync(Guid id);
    }
}
