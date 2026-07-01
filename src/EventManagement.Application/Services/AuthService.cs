namespace EventManagement.Application.Services;

using EventManagement.Application.DTOs.Auth;
using EventManagement.Application.Results;
using EventManagement.Domain.Interfaces;
using AutoMapper;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.IdentityModel.Tokens;
using Microsoft.Extensions.Configuration;
using BCrypt.Net;

public class AuthService : IAuthService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    private readonly IConfiguration _configuration;
    private const int TokenExpirationSeconds = 3600; // 1 hora

    public AuthService(IUnitOfWork unitOfWork, IMapper mapper, IConfiguration configuration)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
        _configuration = configuration;
    }

    public async Task<OperationResult<LoginResponseDto>> LoginAsync(
        LoginRequestDto request,
        CancellationToken cancellationToken = default)
    {
        // Buscar usuario por email y traer sus roles en una sola consulta
        var user = await _unitOfWork.UserRepository.GetByEmailWithRolesAsync(request.Email, cancellationToken);

        if (user == null)
            return OperationResult<LoginResponseDto>.UnauthorizedResult("Email o contraseña incorrectos");

        if (!BCrypt.Verify(request.Password, user.PasswordHash))
            return OperationResult<LoginResponseDto>.UnauthorizedResult("Email o contraseña incorrectos");

        var accessToken = GenerateJwtToken(user);
        var refreshToken = Guid.NewGuid().ToString();

        // Guardar refresh token en la base de datos
        var refreshTokenEntity = new Domain.Entities.RefreshToken(
            user.Id,
            refreshToken,
            DateTime.UtcNow.AddDays(7)
        );

        await _unitOfWork.RefreshTokenRepository.AddAsync(refreshTokenEntity, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        var userDto = _mapper.Map<UserDto>(user);
        var response = new LoginResponseDto
        {
            AccessToken = accessToken,
            RefreshToken = refreshToken,
            ExpiresIn = TokenExpirationSeconds,
            User = new UserDto
            {
                Id = userDto.Id,
                FirstName = userDto.FirstName,
                LastName = userDto.LastName,
                Email = userDto.Email,
                Role = user.UserRoles.FirstOrDefault()?.Role?.Name!
            }
        };

        return OperationResult<LoginResponseDto>.SuccessResult(response);

        return OperationResult<LoginResponseDto>.SuccessResult(response);
    }

    public async Task<OperationResult<RefreshTokenResponseDto>> RefreshTokenAsync(
        RefreshTokenRequestDto request,
        CancellationToken cancellationToken = default)
    {
        var refreshToken = await _unitOfWork.RefreshTokenRepository.GetByTokenAsync(request.RefreshToken, cancellationToken);

        if (refreshToken == null || refreshToken.ExpiresAt < DateTime.UtcNow)
            return OperationResult<RefreshTokenResponseDto>.UnauthorizedResult("Refresh token inválido o expirado");

        var user = await _unitOfWork.UserRepository.GetByIdAsync(refreshToken.UserId, cancellationToken);
        if (user == null)
            return OperationResult<RefreshTokenResponseDto>.UnauthorizedResult("Usuario no encontrado");

        var newAccessToken = GenerateJwtToken(user);

        var response = new RefreshTokenResponseDto
        {
            AccessToken = newAccessToken,
            ExpiresIn = TokenExpirationSeconds
        };

        return OperationResult<RefreshTokenResponseDto>.SuccessResult(response);
    }

    public async Task<OperationResult<bool>> LogoutAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        // TODO: Invalidar refresh tokens del usuario
        // Por ahora solo retornamos éxito

        return OperationResult<bool>.SuccessResult(true);
    }

    private string GenerateJwtToken(Domain.Entities.User user)
    {
        var jwtSettings = _configuration.GetSection("Jwt");
        var secretKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSettings["SecretKey"]!));
        var credentials = new SigningCredentials(secretKey, SecurityAlgorithms.HmacSha256);

        var claims = new List<Claim>
        {
            new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new Claim(ClaimTypes.Email, user.Email),
            new Claim(ClaimTypes.Name, $"{user.FirstName} {user.LastName}"),
            new Claim("FirstName", user.FirstName),
            new Claim("LastName", user.LastName)
        };

        // Add roles from UserRole relationships (already loaded by Include)
        foreach (var userRole in user.UserRoles)
        {
            if (userRole.Role != null)
                claims.Add(new Claim(ClaimTypes.Role, userRole.Role.Name));
        }

        var token = new JwtSecurityToken(
            issuer: jwtSettings["Issuer"],
            audience: jwtSettings["Audience"],
            claims: claims,
            expires: DateTime.UtcNow.AddMinutes(int.Parse(jwtSettings["ExpirationMinutes"]!)),
            signingCredentials: credentials
        );

        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}
