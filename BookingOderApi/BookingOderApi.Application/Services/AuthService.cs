using AutoMapper;
using BookingOderApi.Application.DTOs.Auth;
using BookingOderApi.Application.Constants;
using BookingOderApi.Application.Exceptions;
using BookingOderApi.Application.Interfaces;
using BookingOderApi.Domain.Entities;

namespace BookingOderApi.Application.Services;

public class AuthService : IAuthService
{
    private readonly IUserRepository _userRepository;
    private readonly IRoleRepository _roleRepository;
    private readonly IPasswordHasher _passwordHasher;
    private readonly ITokenService _tokenService;
    private readonly IMapper _mapper;

    public AuthService(
        IUserRepository userRepository,
        IRoleRepository roleRepository,
        IPasswordHasher passwordHasher,
        ITokenService tokenService,
        IMapper mapper)
    {
        _userRepository = userRepository;
        _roleRepository = roleRepository;
        _passwordHasher = passwordHasher;
        _tokenService = tokenService;
        _mapper = mapper;
    }

    public async Task<AuthResponseDto> LoginAsync(LoginRequestDto request, CancellationToken cancellationToken = default)
    {
        var user = await _userRepository.GetByUsernameAsync(request.Username.Trim().ToLowerInvariant(), cancellationToken);

        if (user is null || !_passwordHasher.Verify(request.Password, user.PasswordHash))
        {
            throw new UnauthorizedException();
        }

        EnsureUserIsActive(user);

        return BuildAuthResponse(user);
    }

    public async Task<AuthResponseDto> RegisterAsync(RegisterRequestDto request, CancellationToken cancellationToken = default)
    {
        if (await _userRepository.ExistsByUsernameAsync(request.Username, cancellationToken: cancellationToken))
        {
            throw new ConflictException("Username already exists.");
        }

        var staffRole = await _roleRepository.GetByNameAsync(AppRoles.Staff, cancellationToken);
        if (staffRole is null)
        {
            throw new NotFoundException("Default role not found.");
        }

        var user = new User
        {
            FullName = request.FullName.Trim(),
            Username = request.Username.Trim().ToLowerInvariant(),
            PasswordHash = _passwordHasher.Hash(request.Password),
            RoleId = staffRole.Id,
            IsActive = true,
            CreatedAt = DateTime.UtcNow
        };

        var createdUser = await _userRepository.AddAsync(user, cancellationToken);
        createdUser.Role = staffRole;

        return BuildAuthResponse(createdUser);
    }

    public async Task<UserDto> GetCurrentUserAsync(int userId, CancellationToken cancellationToken = default)
    {
        var user = await _userRepository.GetByIdAsync(userId, cancellationToken);

        if (user is null)
        {
            throw new NotFoundException("User not found.");
        }

        EnsureUserIsActive(user);

        return _mapper.Map<UserDto>(user);
    }

    public async Task ChangePasswordAsync(int userId, ChangePasswordRequestDto request, CancellationToken cancellationToken = default)
    {
        var user = await _userRepository.GetByIdAsync(userId, cancellationToken);

        if (user is null)
        {
            throw new NotFoundException("User not found.");
        }

        EnsureUserIsActive(user);

        if (!_passwordHasher.Verify(request.CurrentPassword, user.PasswordHash))
        {
            throw new UnauthorizedException("Current password is incorrect.");
        }

        user.PasswordHash = _passwordHasher.Hash(request.NewPassword);
        user.UpdatedAt = DateTime.UtcNow;

        await _userRepository.UpdateAsync(user, cancellationToken);
    }

    private static void EnsureUserIsActive(User user)
    {
        if (!user.IsActive)
        {
            throw new ForbiddenException("Account is disabled.");
        }
    }

    private AuthResponseDto BuildAuthResponse(User user)
    {
        var roleName = user.Role.Name;
        var token = _tokenService.GenerateToken(user.Id, user.Username, roleName);

        return new AuthResponseDto
        {
            Auth = token,
            User = _mapper.Map<UserDto>(user)
        };
    }
}
