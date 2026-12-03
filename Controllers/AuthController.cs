using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SwagotoPortfolio.Api.Data;
using SwagotoPortfolio.Api.Models;
using SwagotoPortfolio.Api.Services;

namespace SwagotoPortfolio.Api.Controllers;

[ApiController]
[Route("api/auth")]
public sealed class AuthController(
    PortfolioDbContext db,
    PasswordService passwordService,
    JwtTokenService jwtService) : ControllerBase
{
    [HttpPost("login")]
    public async Task<ActionResult<LoginResponse>> Login([FromBody] LoginRequest req)
    {
        string normalized = req.Username.Trim().ToLowerInvariant();
        AdminUser? user = await db.AdminUsers
            .FirstOrDefaultAsync(u => u.Username.ToLower() == normalized || u.Email.ToLower() == normalized);

        if (user is null || !passwordService.VerifyPassword(req.Password, user.PasswordHash, user.Salt))
        {
            return Unauthorized(new { message = "Invalid username or password." });
        }

        var (token, expiresAtUtc) = jwtService.GenerateToken(user);
        return Ok(new LoginResponse(
            token,
            expiresAtUtc,
            new AdminUserDto(user.Id, user.Username, user.DisplayName, user.Email, user.UpdatedAtUtc)));
    }

    [Authorize]
    [HttpGet("me")]
    public async Task<ActionResult<AdminUserDto>> Me()
    {
        if (!int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out int userId))
        {
            return Unauthorized();
        }

        AdminUser? user = await db.AdminUsers.AsNoTracking().FirstOrDefaultAsync(u => u.Id == userId);
        return user is null
            ? Unauthorized()
            : Ok(new AdminUserDto(user.Id, user.Username, user.DisplayName, user.Email, user.UpdatedAtUtc));
    }

    [Authorize]
    [HttpPost("change-password")]
    public async Task<IActionResult> ChangePassword([FromBody] ChangePasswordRequest req)
    {
        if (!int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out int userId))
        {
            return Unauthorized();
        }

        AdminUser? user = await db.AdminUsers.FirstOrDefaultAsync(u => u.Id == userId);
        if (user is null) return Unauthorized();

        if (!passwordService.VerifyPassword(req.CurrentPassword, user.PasswordHash, user.Salt))
        {
            return BadRequest(new { message = "Current password is incorrect." });
        }

        var (hash, salt) = passwordService.HashPassword(req.NewPassword);
        user.PasswordHash = hash;
        user.Salt = salt;
        user.UpdatedAtUtc = DateTime.UtcNow;

        await db.SaveChangesAsync();
        return Ok(new { message = "Password updated successfully." });
    }
}
