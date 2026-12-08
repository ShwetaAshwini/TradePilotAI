using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using TradePilot.Application.DTOs;
using TradePilot.Application.Interfaces;
using TradePilot.Domain.Entities;
using TradePilot.Infrastructure.Configuration;
using TradePilot.Infrastructure.Persistence;

namespace TradePilot.Infrastructure.Identity;

public sealed class AuthService : IAuthService
{
    private static readonly SemaphoreSlim RoleCreationLock = new(1, 1);
    private readonly UserManager<ApplicationUser> _users;
    private readonly RoleManager<IdentityRole<Guid>> _roles;
    private readonly TradePilotDbContext _db;
    private readonly JwtOptions _jwt;
    private readonly IPasswordResetNotifier _passwordResetNotifier;

    public AuthService(UserManager<ApplicationUser> users, RoleManager<IdentityRole<Guid>> roles, TradePilotDbContext db, IOptions<JwtOptions> jwt, IPasswordResetNotifier passwordResetNotifier)
    {
        _users = users;
        _roles = roles;
        _db = db;
        _jwt = jwt.Value;
        _passwordResetNotifier = passwordResetNotifier;
    }

    public async Task<AuthResponse> RegisterAsync(RegisterRequest request, CancellationToken cancellationToken = default)
    {
        var normalizedEmail = request.Email.Trim().ToUpperInvariant();
        if (await _users.FindByEmailAsync(normalizedEmail) is not null)
            throw new InvalidOperationException("An account with this email already exists.");

        await EnsureRoleAsync("FreeUser");

        var user = new ApplicationUser
        {
            Id = Guid.NewGuid(),
            Email = request.Email.Trim(),
            UserName = request.Email.Trim(),
            DisplayName = string.IsNullOrWhiteSpace(request.DisplayName) ? null : request.DisplayName.Trim(),
            EmailConfirmed = false
        };

        var result = await _users.CreateAsync(user, request.Password);
        if (!result.Succeeded)
            throw new InvalidOperationException(string.Join(" ", result.Errors.Select(x => x.Description)));

        var roleResult = await _users.AddToRoleAsync(user, "FreeUser");
        if (!roleResult.Succeeded)
            throw new InvalidOperationException(string.Join(" ", roleResult.Errors.Select(x => x.Description)));

        return await IssueAsync(user, cancellationToken);
    }

    public async Task<AuthResponse> LoginAsync(LoginRequest request, CancellationToken cancellationToken = default)
    {
        var user = await _users.FindByEmailAsync(request.Email.Trim());
        if (user is null || user.IsDeleted || !await _users.CheckPasswordAsync(user, request.Password))
            throw new UnauthorizedAccessException("Invalid email or password.");

        user.LastLoginAtUtc = DateTimeOffset.UtcNow;
        await _users.UpdateAsync(user);
        return await IssueAsync(user, cancellationToken);
    }

    public async Task<AuthResponse> RefreshAsync(RefreshRequest request, CancellationToken cancellationToken = default)
    {
        var hash = Hash(request.RefreshToken);
        var stored = await _db.RefreshTokens.Include(x => x.User)
            .SingleOrDefaultAsync(x => x.TokenHash == hash, cancellationToken);

        if (stored is null || stored.RevokedAtUtc.HasValue || stored.ExpiresAtUtc <= DateTimeOffset.UtcNow)
            throw new UnauthorizedAccessException("Refresh token is invalid or expired.");

        var replacement = await CreateRefreshTokenAsync(stored.User, cancellationToken);
        stored.RevokedAtUtc = DateTimeOffset.UtcNow;
        stored.ReplacedByTokenId = replacement.Id;
        await _db.SaveChangesAsync(cancellationToken);

        var (accessToken, expires) = await CreateAccessTokenAsync(stored.User);
        var roles = await _users.GetRolesAsync(stored.User);
        return new AuthResponse(accessToken, expires, replacement.RawToken, replacement.ExpiresAtUtc,
            new AuthUserResponse(stored.User.Id, stored.User.Email!, stored.User.DisplayName, roles.ToArray()));
    }

    public async Task LogoutAsync(string refreshToken, CancellationToken cancellationToken = default)
    {
        var hash = Hash(refreshToken);
        var stored = await _db.RefreshTokens.SingleOrDefaultAsync(x => x.TokenHash == hash, cancellationToken);
        if (stored is not null && !stored.RevokedAtUtc.HasValue)
        {
            stored.RevokedAtUtc = DateTimeOffset.UtcNow;
            await _db.SaveChangesAsync(cancellationToken);
        }
    }

    public async Task ForgotPasswordAsync(ForgotPasswordRequest request, CancellationToken cancellationToken = default)
    {
        var user = await _users.FindByEmailAsync(request.Email.Trim());
        if (user is null) return;

        // Email delivery intentionally abstracted. Configure a notification provider before production use.
        _ = await _users.GeneratePasswordResetTokenAsync(user);
    }

    public async Task ResetPasswordAsync(ResetPasswordRequest request, CancellationToken cancellationToken = default)
    {
        var user = await _users.FindByEmailAsync(request.Email.Trim());
        if (user is null) throw new InvalidOperationException("Password reset request is invalid.");

        var result = await _users.ResetPasswordAsync(user, request.Token, request.NewPassword);
        if (!result.Succeeded)
            throw new InvalidOperationException(string.Join(" ", result.Errors.Select(x => x.Description)));
    }

    private async Task<AuthResponse> IssueAsync(ApplicationUser user, CancellationToken cancellationToken)
    {
        var refresh = await CreateRefreshTokenAsync(user, cancellationToken);
        await _db.SaveChangesAsync(cancellationToken);
        var (accessToken, expires) = await CreateAccessTokenAsync(user);
        var roles = await _users.GetRolesAsync(user);
        return new AuthResponse(accessToken, expires, refresh.RawToken, refresh.ExpiresAtUtc,
            new AuthUserResponse(user.Id, user.Email!, user.DisplayName, roles.ToArray()));
    }

    private async Task<(string RawToken, Guid Id, DateTimeOffset ExpiresAtUtc)> CreateRefreshTokenAsync(ApplicationUser user, CancellationToken cancellationToken)
    {
        var rawBytes = RandomNumberGenerator.GetBytes(64);
        var rawToken = Convert.ToBase64String(rawBytes).Replace("+", "-").Replace("/", "_").TrimEnd('=');
        var expires = DateTimeOffset.UtcNow.AddDays(_jwt.RefreshTokenDays);
        var entity = new RefreshToken
        {
            Id = Guid.NewGuid(),
            UserId = user.Id,
            TokenHash = Hash(rawToken),
            ExpiresAtUtc = expires
        };
        _db.RefreshTokens.Add(entity);
        await _db.SaveChangesAsync(cancellationToken);
        return (rawToken, entity.Id, expires);
    }

    private async Task<(string Token, DateTimeOffset ExpiresAtUtc)> CreateAccessTokenAsync(ApplicationUser user)
    {
        var roles = await _users.GetRolesAsync(user);
        var expires = DateTimeOffset.UtcNow.AddMinutes(_jwt.AccessTokenMinutes);
        var claims = new List<Claim>
        {
            new(JwtRegisteredClaimNames.Sub, user.Id.ToString()),
            new(JwtRegisteredClaimNames.Email, user.Email ?? string.Empty),
            new(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
            new(ClaimTypes.NameIdentifier, user.Id.ToString())
        };
        claims.AddRange(roles.Select(role => new Claim(ClaimTypes.Role, role)));

        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_jwt.Secret));
        var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
        var token = new JwtSecurityToken(_jwt.Issuer, _jwt.Audience, claims, expires: expires.UtcDateTime, signingCredentials: credentials);
        return (new JwtSecurityTokenHandler().WriteToken(token), expires);
    }

    private async Task EnsureRoleAsync(string role)
    {
        await RoleCreationLock.WaitAsync();
        try
        {
            if (await _roles.RoleExistsAsync(role))
                return;

            var result = await _roles.CreateAsync(new IdentityRole<Guid>(role));
            if (!result.Succeeded && !await _roles.RoleExistsAsync(role))
                throw new InvalidOperationException(string.Join(" ", result.Errors.Select(x => x.Description)));
        }
        finally
        {
            RoleCreationLock.Release();
        }
    }

    private static string Hash(string token)
    {
        var bytes = SHA256.HashData(Encoding.UTF8.GetBytes(token));
        return Convert.ToHexString(bytes);
    }
}
