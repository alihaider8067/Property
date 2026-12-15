using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Property.Application.Features.Property.Command.CreateProperty;
using Property.Application.Features.Property.Command.DeleteProperty;
using Property.Application.Features.Property.Command.UpdateProperty;
using Property.Application.Features.Property.Queries.GetPropertyById;
using Property.Application.Features.Property.Queries.GetPropertyByList;

namespace Property.Api.Controllers;

[Route("api/[controller]")]
[ApiController]
public class PropertyController : ControllerBase
{
    private const long MaxImageBytes = 2 * 1024 * 1024;

    private static readonly HashSet<string> AllowedExtensions =
        new(StringComparer.OrdinalIgnoreCase) { ".png", ".jpg", ".jpeg", ".webp" };

    private readonly IMediator _mediator;
    private readonly IWebHostEnvironment _env;

    public PropertyController(IMediator mediator, IWebHostEnvironment env)
    {
        _mediator = mediator;
        _env = env;
    }

    // Public: Get all properties
    [AllowAnonymous]
    [HttpGet]
    [ProducesResponseType(typeof(List<GetPropertyByListDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAllProperties()
    {
        var properties = await _mediator.Send(
            new GetPropertyByListCommand());

        return Ok(properties);
    }

    // Public: Get property by ID
    [AllowAnonymous]
    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetPropertyById(Guid id)
    {
        var property = await _mediator.Send(
            new GetPropertyByIdCommand { Id = id });

        if (property == null)
            return NotFound("Property not found.");

        return Ok(property);
    }

    // Admin: Create property with image
    [Authorize(Roles = "Admin")]
    [HttpPost]
    [Consumes("multipart/form-data")]
    public async Task<IActionResult> CreateProperty([FromForm] CreatePropertyDto dto)
    {

        if (dto.ImageFile is null || dto.ImageFile.Length == 0)
        {
            ModelState.AddModelError(
                nameof(dto.ImageFile),
                "Image is required."
            );
        }
        else
        {
            var ext = Path.GetExtension(dto.ImageFile.FileName);

            if (!AllowedExtensions.Contains(ext))
                ModelState.AddModelError(
                    nameof(dto.ImageFile),
                    "Only PNG, JPG or WEBP is allowed."
                );

            if (dto.ImageFile.Length > MaxImageBytes)
                ModelState.AddModelError(
                    nameof(dto.ImageFile),
                    "Image must be smaller than 2MB."
                );
        }

        if (!ModelState.IsValid)
            return ValidationProblem(ModelState);

        
        var (fullPath, imageUrl) = await SaveImageAsync(dto.ImageFile!);

        
        dto.ImageUrl = imageUrl;

        
        var response = await _mediator.Send(new CreatePropertyCommand
        {
            CreatePropertyDto = dto
        });

      
        if (!response.Success)
        {
            DeleteFileIfExists(fullPath);
            return BadRequest(response);
        }

        return CreatedAtAction(
            nameof(GetPropertyById),
            new { id = response.Id },
            response);
    }

    // Admin: Update property
    [Authorize(Roles = "Admin")]
    [HttpPut("{id:guid}")]
    public async Task<IActionResult> UpdateProperty(
        Guid id,
        [FromBody] UpdatePropertyCommand command)
    {
        command.Id = id;

        var response = await _mediator.Send(command);

        if (!response.Success)
            return BadRequest(response);

        return Ok(response);
    }

    // Admin: Delete property
    [Authorize(Roles = "Admin")]
    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> DeleteProperty(Guid id)
    {
        var response = await _mediator.Send(
            new DeletePropertyCommand { Id = id });

        if (!response.Success)
            return BadRequest(response);

        return Ok(response);
    }

    // ---------- Helpers ----------
    private async Task<(string FullPath, string ImageUrl)> SaveImageAsync(IFormFile image)
    {
        var webRoot = _env.WebRootPath ?? Path.Combine(_env.ContentRootPath, "wwwroot");
        var folder = Path.Combine(webRoot, "images", "properties");
        Directory.CreateDirectory(folder);

        var ext = Path.GetExtension(image.FileName).ToLowerInvariant();
        var fileName = $"{Guid.NewGuid():N}{ext}";
        var fullPath = Path.Combine(folder, fileName);

        await using var stream = new FileStream(fullPath, FileMode.Create);
        await image.CopyToAsync(stream);

        return (fullPath, $"/images/properties/{fileName}");
    }

    private static void DeleteFileIfExists(string path)
    {
        if (System.IO.File.Exists(path)) System.IO.File.Delete(path);
    }
}