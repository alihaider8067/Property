using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Text;

namespace Property.Application.Features.Property.Queries.GetPropertyById;

public class GetPropertyByIdDto
{
    public decimal? Area { get; set; }
    public string? City { get; set; }
    public int Room { get; set; }
    public decimal? Price { get; set; }
    public string? Slug { get; set; }
    public string? ImageUrl { get; set; }
    public IFormFile? ImageFile { get; set; }
}
