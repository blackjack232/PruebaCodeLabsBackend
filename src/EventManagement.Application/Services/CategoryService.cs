namespace EventManagement.Application.Services;

using EventManagement.Application.DTOs.Categories;
using EventManagement.Application.Results;
using EventManagement.Domain.Interfaces;
using AutoMapper;

public class CategoryService : ICategoryService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public CategoryService(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<OperationResult<IEnumerable<CategoryDto>>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var categories = await _unitOfWork.CategoryRepository.GetAllAsync(cancellationToken);
        var categoryDtos = _mapper.Map<IEnumerable<CategoryDto>>(categories);
        return OperationResult<IEnumerable<CategoryDto>>.SuccessResult(categoryDtos);
    }

    public async Task<OperationResult<CategoryDto>> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var category = await _unitOfWork.CategoryRepository.GetByIdAsync(id, cancellationToken);

        if (category == null)
            return OperationResult<CategoryDto>.NotFoundResult("Categoría no encontrada");

        var categoryDto = _mapper.Map<CategoryDto>(category);
        return OperationResult<CategoryDto>.SuccessResult(categoryDto);
    }

    public async Task<OperationResult<CategoryDto>> CreateAsync(CreateCategoryDto request, CancellationToken cancellationToken = default)
    {
        var category = _mapper.Map<Domain.Entities.Category>(request);

        await _unitOfWork.CategoryRepository.AddAsync(category, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        var categoryDto = _mapper.Map<CategoryDto>(category);
        return OperationResult<CategoryDto>.CreatedResult(categoryDto);
    }

    public async Task<OperationResult<CategoryDto>> UpdateAsync(Guid id, UpdateCategoryDto request, CancellationToken cancellationToken = default)
    {
        var category = await _unitOfWork.CategoryRepository.GetByIdAsync(id, cancellationToken);

        if (category == null)
            return OperationResult<CategoryDto>.NotFoundResult("Categoría no encontrada");

        _mapper.Map(request, category);
        _unitOfWork.CategoryRepository.Update(category);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        var categoryDto = _mapper.Map<CategoryDto>(category);
        return OperationResult<CategoryDto>.SuccessResult(categoryDto);
    }

    public async Task<OperationResult<bool>> DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var category = await _unitOfWork.CategoryRepository.GetByIdAsync(id, cancellationToken);

        if (category == null)
            return OperationResult<bool>.NotFoundResult("Categoría no encontrada");

        _unitOfWork.CategoryRepository.Delete(category);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return OperationResult<bool>.SuccessResult(true);
    }
}
