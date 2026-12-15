namespace Property.Domain;
public class Property
{
    public Guid Id { get; set; }
    public decimal? Area { get; set; }
    public string? City { get; set; }
    public decimal? Price { get; set; }
    public int Room { get; set; }
    public string? Slug { get; set; }
    public string? ImageUrl { get; set; }
}
