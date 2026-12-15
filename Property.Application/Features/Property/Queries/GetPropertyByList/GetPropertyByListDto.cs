

using Microsoft.AspNetCore.Http;

namespace Property.Application.Features.Property.Queries.GetPropertyByList;

public class GetPropertyByListDto
{
    public Guid Id { get; set; }
    public decimal? Area { get; set; }
    public string? City { get; set; }
    public int Room { get; set; }
    public decimal? Price { get; set; }
    public string? Slug { get; set; }
    public string? ImageUrl { get; set; }
    public IFormFile? ImageFile { get; set; }
}
