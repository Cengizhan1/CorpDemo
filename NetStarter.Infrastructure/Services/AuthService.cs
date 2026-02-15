using System.Security.Claims;
using FluentValidation;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using NetStarter.Application.DTOs.Auth;
using NetStarter.Application.DTOs.Common;
using NetStarter.Application.Interfaces;
using NetStarter.Domain.Exceptions;
using NetStarter.Infrastructure.Context;
using NetStarter.Infrastructure.Identity;
using ValidationException = NetStarter.Domain.Exceptions.ValidationException;

namespace NetStarter.Infrastructure.Services;

public class AuthService : IAuthService
{
    private readonly UserManager<AppUser> _userManager;
    private readonly ITokenService _tokenService;
    private readonly AppDbContext _context;
    private readonly IServiceProvider _serviceProvider;
    private readonly IConfiguration _configuration;

    public AuthService(
        UserManager<AppUser> userManager,
        ITokenService tokenService,
        AppDbContext context,
        IServiceProvider serviceProvider,
        IConfiguration configuration)
    {
        _userManager = userManager;
        _tokenService = tokenService;
        _context = context;
        _serviceProvider = serviceProvider;
        _configuration = configuration;
    }

    public async Task<ApiResponse<AuthResponse>> LoginAsync(LoginRequest request)
    {
        await ValidateAsync(request);

        var user = await _userManager.FindByEmailAsync(request.Email)
            ?? throw new UnauthorizedException("E-posta veya şifre hatalı.");

        if (!user.IsActive)
            throw new ForbiddenException("Hesabınız deaktif edilmiş.");

        var isPasswordValid = await _userManager.CheckPasswordAsync(user, request.Password);
        if (!isPasswordValid)
            throw new UnauthorizedException("E-posta veya şifre hatalı.");

        return await GenerateAuthResponseAsync(user);
    }

    public async Task<ApiResponse<AuthResponse>> RegisterAsync(RegisterRequest request)
    {
        await ValidateAsync(request);

        var existingUser = await _userManager.FindByEmailAsync(request.Email);
        if (existingUser is not null)
            throw new ConflictException("Bu e-posta adresi zaten kayıtlı.");

        var user = new AppUser
        {
            UserName = request.Email,
            Email = request.Email,
            FirstName = request.FirstName,
            LastName = request.LastName,
            CreatedDate = DateTime.UtcNow
        };

        var result = await _userManager.CreateAsync(user, request.Password);
        if (!result.Succeeded)
        {
            var errors = result.Errors.Select(e => e.Description).ToList();
            throw new BadRequestException(errors);
        }

        await _userManager.AddToRoleAsync(user, "Editor");

        return await GenerateAuthResponseAsync(user);
    }

    public async Task<ApiResponse<AuthResponse>> RefreshTokenAsync(RefreshTokenRequest request)
    {
        var principal = _tokenService.GetPrincipalFromExpiredToken(request.AccessToken)
            ?? throw new UnauthorizedException("Geçersiz token.");

        var userId = principal.FindFirstValue(ClaimTypes.NameIdentifier)
            ?? throw new UnauthorizedException("Geçersiz token.");

        var storedToken = await _context.Set<RefreshToken>()
            .FirstOrDefaultAsync(x =>
                x.Token == request.RefreshToken &&
                x.UserId == userId &&
                !x.IsRevoked &&
                x.ExpiresAt > DateTime.UtcNow);

        if (storedToken is null)
            throw new UnauthorizedException("Geçersiz veya süresi dolmuş refresh token.");

        storedToken.IsRevoked = true;
        await _context.SaveChangesAsync();

        var user = await _userManager.FindByIdAsync(userId)
            ?? throw new UnauthorizedException("Kullanıcı bulunamadı.");

        return await GenerateAuthResponseAsync(user);
    }

    private async Task<ApiResponse<AuthResponse>> GenerateAuthResponseAsync(AppUser user)
    {
        var roles = await _userManager.GetRolesAsync(user);
        var accessToken = _tokenService.GenerateAccessToken(user.Id, user.Email!, roles);
        var refreshToken = _tokenService.GenerateRefreshToken();

        var refreshTokenExpirationDays = _configuration.GetValue("JwtSettings:RefreshTokenExpirationDays", 7);

        var expiredTokens = await _context.Set<RefreshToken>()
            .Where(x => x.UserId == user.Id && (x.IsRevoked || x.ExpiresAt <= DateTime.UtcNow))
            .ToListAsync();
        _context.Set<RefreshToken>().RemoveRange(expiredTokens);

        _context.Set<RefreshToken>().Add(new RefreshToken
        {
            Token = refreshToken,
            UserId = user.Id,
            ExpiresAt = DateTime.UtcNow.AddDays(refreshTokenExpirationDays),
            CreatedAt = DateTime.UtcNow
        });
        await _context.SaveChangesAsync();

        var accessTokenExpirationMinutes = _configuration.GetValue("JwtSettings:AccessTokenExpirationMinutes", 30);

        var response = new AuthResponse
        {
            AccessToken = accessToken,
            RefreshToken = refreshToken,
            AccessTokenExpiration = DateTime.UtcNow.AddMinutes(accessTokenExpirationMinutes),
            Email = user.Email!,
            Roles = roles.ToList()
        };

        return ApiResponse<AuthResponse>.Succeed(response);
    }

    private async Task ValidateAsync<T>(T request)
    {
        var validator = _serviceProvider.GetService<IValidator<T>>();
        if (validator is null) return;

        var result = await validator.ValidateAsync(request);
        if (!result.IsValid)
        {
            var errors = result.Errors
                .GroupBy(e => e.PropertyName)
                .ToDictionary(g => g.Key, g => g.Select(e => e.ErrorMessage).ToList());
            throw new ValidationException(errors);
        }
    }
}
