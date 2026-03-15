using CarApp.Application.DTOs;
using CarApp.Application.Interfaces.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CarApp.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class CarModelController : ControllerBase
    {
        private readonly ICarModelService _carModelService;
        private readonly IWebHostEnvironment _env;

        public CarModelController(ICarModelService carModelService, IWebHostEnvironment env)
        {
            _carModelService = carModelService;
            _env = env;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll([FromQuery] string? searchName, [FromQuery] string? searchCode)
        {
            var models = await _carModelService.GetAllAsync(searchName, searchCode);
            return Ok(models);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var model = await _carModelService.GetByIdAsync(id);
            if (model is null) return NotFound(new
            {
                Message = $"Car model {id} not found"
            });
            return Ok(model);
        }

        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Create(CreateCarModelDto dto)
        {
            var newId = await _carModelService.CreateAsync(dto);
            if (newId == 0) return BadRequest(new
            {
                Message = "Error creating car model"
            });

            return CreatedAtAction(
                nameof(GetById),
                new { id = newId },
                new { Id = newId });
        }

        [HttpPut("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Update(int id, CreateCarModelDto dto)
        {
            var success = await _carModelService.UpdateAsync(id, dto);
            if (!success) return NotFound(new
            {
                Message = $"Car model {id} not found"
            });
            return NoContent();
        }

        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int id)
        {
            var success = await _carModelService.DeleteAsync(id);
            if (!success) return NotFound(new
            {
                Message = $"Car model {id} not found"
            });
            return NoContent();
        }

        [HttpPost("{id}/images")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> UploadImages(int id, [FromForm] List<IFormFile> images)
        {
            if (images is null || images.Count == 0)
                return BadRequest(new { Message = "No images uploaded" });
            var imageUploads = new List<ImageUploadDto>();
            foreach (var image in images)
            {
                // Validate file size - max 5MB
                if (image.Length > 5 * 1024 * 1024)
                    return BadRequest(new
                    {
                        Message = $"{image.FileName} exceeds 5MB size limit"
                    });
                // Validate File type
                var allowedTypes = new[] { "image/jpeg", "image/jpg", "image/png", "image/webp" };
                if (!allowedTypes.Contains(image.ContentType.ToLower()))
                    return BadRequest(new { Message = $"{image.FileName} is not a valid image type" });

                // Create folder if it doesn't exist
                var uploadsFolder = Path.Combine(_env.WebRootPath ??
                    Path.Combine(Directory.GetCurrentDirectory(), "wwwroot"), "uploads");

                var uniqueName = $"{Guid.NewGuid()}_{image.FileName}";
                var filePath = Path.Combine(uploadsFolder, uniqueName);

                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await image.CopyToAsync(stream);
                }

                imageUploads.Add(new ImageUploadDto
                {
                    FileName = uniqueName,
                    FilePath = $"/uploads/{uniqueName}",
                    IsDefault = false
                });
            }
            var result = await _carModelService.UploadImageAsync(id, imageUploads);
            if (!result)
                return NotFound(new
                {
                    Message = $"Car model {id} not found"
                });


            return Ok(new { Message = $"{images.Count} image(s) uploaded successfully" });
        }
    }
}