using IT_FileUpload.Models;
using Microsoft.AspNetCore.Mvc;

namespace IT_FileUpload.Controllers
{
    public class FileController(IWebHostEnvironment webHostEnvironment) : Controller
    {
        private readonly string[] permittedExtension = { ".txt", ".pdf", ".docx", ".xlsx", ".jpg", ".jpeg", ".png" };
        private const long fileSizeLimit = 5 * 1024 * 1024; // 5 MB
        public IActionResult Upload() => View();
        [HttpPost]
        public async Task<IActionResult> Upload(FileUploadViewModel fileUploadViewModel)
        {
            if (fileUploadViewModel.File == null || fileUploadViewModel.File.Length == 0)
            {
                return BadRequest("No file selected for upload.");
            }
            if (fileUploadViewModel.File.Length > fileSizeLimit)
            {
                return BadRequest("File size exceeds the limit of 5 MB.");
            }
            if (!permittedExtension.Contains(Path.GetExtension(fileUploadViewModel.File.FileName).ToLower()))
            {
                return BadRequest("File type is not permitted.");
            }

            string uploadPath = Path.Combine(webHostEnvironment.WebRootPath, "uploads", fileUploadViewModel.File.FileName);

            if (!Directory.Exists(Path.Combine(webHostEnvironment.WebRootPath, "uploads")))
            {
                Directory.CreateDirectory(uploadPath);
            }

            var extension = Path.GetExtension(fileUploadViewModel.File.FileName).ToLower();
            var trustedFileName = $"{Guid.NewGuid()}{extension}";

            string filePath = Path.Combine(uploadPath, trustedFileName);

            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await fileUploadViewModel.File.CopyToAsync(stream);
            }
            ViewBag.Message = "File uploaded successfully!";

            return View();
}

public IActionResult ListFiles()
{
    string uploadPath = Path.Combine(webHostEnvironment.WebRootPath, "uploads");
    if (!Directory.Exists(uploadPath))
    {
        return View(new List<string>());
    }
    var files = Directory.GetFiles(uploadPath).Select(Path.GetFileName).ToList();
    return View(files);
}

public IActionResult Download(string fileName)
{
    if (string.IsNullOrEmpty(fileName))
    {
        return BadRequest("File name must be provided.");
    }

    string filePath = Path.Combine(webHostEnvironment.WebRootPath, "uploads", fileName);

    if (System.IO.File.Exists(filePath))
    {
        var memory = new MemoryStream();
        using (var stream = new FileStream(filePath, FileMode.Open))
        {
            stream.CopyTo(memory);
        }
        memory.Position = 0;
        return File(memory, GetContentType(filePath), fileName);
    }

    return NotFound();
}

private string GetContentType(string path)
{
    var provider = new Microsoft.AspNetCore.StaticFiles.FileExtensionContentTypeProvider();
    if (!provider.TryGetContentType(path, out var contentType))
    {
        contentType = "application/octet-stream";
    }
    return contentType;
}
    }
}
