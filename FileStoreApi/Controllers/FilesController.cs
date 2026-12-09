using FileStoreApi.Services.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using ZstdSharp.Unsafe;

namespace FileStoreApi.Controllers
{
    [Route("files")]
    [ApiController]
    public class FilesController : ControllerBase
    {
        private readonly IFileStore _fileStore;

        public FilesController(IFileStore fileStore)
        {
            _fileStore = fileStore;
        }

        [RequestSizeLimit(1_100_000_000)]
        [RequestFormLimits(MultipartBodyLengthLimit = 1_100_000_000)]
        [HttpPost("upload")]
        public async Task<IActionResult> Upload(IFormFile formFile)
        {
            var up = await _fileStore.UploadAsync(formFile);
            if (up is null) return StatusCode(404, up);
            return StatusCode(201, up);
        }

        [HttpGet("download")]
        public async Task<IActionResult> Download(Guid id)
        {
            var down = await _fileStore.DownloadAsync(id) as Models.File;
            if (down is null) return StatusCode(404, down);
            return Ok(File(down.FileData!, down.ContentType!, down.FileName));
        }

        [HttpGet("all")]
        public async Task<IActionResult> GetAll()
        {
            var files = await _fileStore.GetAllAsync();
            return Ok(files);
        }

        [RequestSizeLimit(1_100_000_000)]
        [RequestFormLimits(MultipartBodyLengthLimit = 1_100_000_000)]
        [HttpPut("update")]
        public async Task<IActionResult> Update(Guid id, IFormFile formFile)
        {
            var res = await _fileStore.UpdateAsync(id, formFile);
            if (res is null) return StatusCode(404, res);
            return Ok(res);
        }

        [HttpDelete("delete")]
        public async Task<IActionResult> Delete(Guid id)
        {
            var res = await _fileStore.DeleteAsync(id);
            if (res is null) return StatusCode(404, res);
            return Ok(res);
        }
    }
}
