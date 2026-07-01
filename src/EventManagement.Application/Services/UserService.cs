namespace EventManagement.Application.Services;

using EventManagement.Application.DTOs.Users;
using EventManagement.Application.Results;
using EventManagement.Domain.Interfaces;
using AutoMapper;

public class UserService : IUserService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public UserService(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<OperationResult<UserProfileDto>> GetProfileAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        var user = await _unitOfWork.UserRepository.GetByIdAsync(userId, cancellationToken);

        if (user == null)
            return OperationResult<UserProfileDto>.NotFoundResult("Usuario no encontrado");

        var userDto = _mapper.Map<UserProfileDto>(user);
        return OperationResult<UserProfileDto>.SuccessResult(userDto);
    }

    public async Task<OperationResult<UserProfileDto>> UpdateProfileAsync(
        Guid userId,
        UpdateUserDto request,
        CancellationToken cancellationToken = default)
    {
        var user = await _unitOfWork.UserRepository.GetByIdAsync(userId, cancellationToken);

        if (user == null)
            return OperationResult<UserProfileDto>.NotFoundResult("Usuario no encontrado");

        _mapper.Map(request, user);
        _unitOfWork.UserRepository.Update(user);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        var userDto = _mapper.Map<UserProfileDto>(user);
        return OperationResult<UserProfileDto>.SuccessResult(userDto);
    }

    public async Task<OperationResult<bool>> ChangePasswordAsync(
        Guid userId,
        string currentPassword,
        string newPassword,
        CancellationToken cancellationToken = default)
    {
        var user = await _unitOfWork.UserRepository.GetByIdAsync(userId, cancellationToken);

        if (user == null)
            return OperationResult<bool>.NotFoundResult("Usuario no encontrado");

        // TODO: Implementar verificación de contraseña actual y hashing de nueva contraseña
        // Por ahora solo actualizamos (esto es un placeholder)
        user.PasswordHash = newPassword; // En producción, hashear la contraseña

        _unitOfWork.UserRepository.Update(user);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return OperationResult<bool>.SuccessResult(true);
    }

    public async Task<OperationResult<IEnumerable<UserProfileDto>>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var users = await _unitOfWork.UserRepository.GetAllAsync(cancellationToken);
        var userDtos = _mapper.Map<IEnumerable<UserProfileDto>>(users);
        return OperationResult<IEnumerable<UserProfileDto>>.SuccessResult(userDtos);
    }

    public async Task<OperationResult<bool>> DeleteAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        var user = await _unitOfWork.UserRepository.GetByIdAsync(userId, cancellationToken);

        if (user == null)
            return OperationResult<bool>.NotFoundResult("Usuario no encontrado");

        _unitOfWork.UserRepository.Delete(user);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return OperationResult<bool>.SuccessResult(true);
    }
}
