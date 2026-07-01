namespace EventManagement.Application.Services;

using EventManagement.Application.DTOs.Categories;
using EventManagement.Application.Results;

public interface ICategoryService
{
    Task<OperationResult<IEnumerable<CategoryDto>>> GetAllAsync(CancellationToken cancellationToken = default);

    Task<OperationResult<CategoryDto>> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);

    Task<OperationResult<CategoryDto>> CreateAsync(CreateCategoryDto request, CancellationToken cancellationToken = default);

    Task<OperationResult<CategoryDto>> UpdateAsync(Guid id, UpdateCategoryDto request, CancellationToken cancellationToken = default);

    Task<OperationResult<bool>> DeleteAsync(Guid id, CancellationToken cancellationToken = default);
}
