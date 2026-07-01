namespace EventManagement.Application.DTOs.Categories;

public record CategoryDto
{
    public required Guid Id { get; init; }

    public required string Name { get; init; }

    public string? Description { get; init; }
}

public record CreateCategoryDto
{
    public required string Name { get; init; }

    public string? Description { get; init; }
}

public record UpdateCategoryDto
{
    public required string Name { get; init; }

    public string? Description { get; init; }
}
