using catdog_backend_domain.Dtos;
using catdog_backend_domain.Exceptions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace catdog_backend_api.Controllers
{
    [ApiController]
    [Authorize]
    [Route("api/uploads")]
    public class UploadsController : ControllerBase
    {
        private const long MaxFileSizeBytes = 5 * 1024 * 1024; // 5 MB

        private static readonly Dictionary<string, string> AllowedContentTypes = new(StringComparer.OrdinalIgnoreCase)
        {
            ["image/jpeg"] = ".jpg",
            ["image/jpg"] = ".jpg",
            ["image/png"] = ".png",
            ["image/webp"] = ".webp"
        };

        private readonly IWebHostEnvironment _environment;

        public UploadsController(IWebHostEnvironment environment)
        {
            _environment = environment;
        }

        [HttpPost]
        [RequestSizeLimit(MaxFileSizeBytes)]
        [ProducesResponseType(typeof(UploadResponseDto), StatusCodes.Status201Created)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
        public async Task<ActionResult<UploadResponseDto>> Upload(IFormFile? file, CancellationToken ct)
        {
            if (file is null || file.Length == 0)
            {
                throw new BadRequestException("Nenhum arquivo de imagem foi enviado.");
            }

            if (file.Length > MaxFileSizeBytes)
            {
                throw new BadRequestException("A imagem excede o limite máximo permitido de 5 MB.");
            }

            if (!AllowedContentTypes.TryGetValue(file.ContentType, out var extension))
            {
                throw new BadRequestException("Formato de imagem não suportado. Envie JPEG, PNG ou WebP.");
            }

            var webRoot = string.IsNullOrWhiteSpace(_environment.WebRootPath)
                ? Path.Combine(_environment.ContentRootPath, "wwwroot")
                : _environment.WebRootPath;

            var uploadsDir = Path.Combine(webRoot, "uploads");
            Directory.CreateDirectory(uploadsDir);

            var fileName = $"{Guid.NewGuid():N}{extension}";
            var filePath = Path.Combine(uploadsDir, fileName);

            await using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await file.CopyToAsync(stream, ct);
            }

            var baseUrl = $"{Request.Scheme}://{Request.Host}";
            var url = $"{baseUrl}/uploads/{fileName}";

            return StatusCode(StatusCodes.Status201Created, new UploadResponseDto { Url = url });
        }
    }
}
