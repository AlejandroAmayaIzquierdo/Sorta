namespace Models;

public class Image
{
    public required Guid Id { get; set; }
    public string? Description { get; set; }

    public List<string> Tags { get; set; } = [];
}