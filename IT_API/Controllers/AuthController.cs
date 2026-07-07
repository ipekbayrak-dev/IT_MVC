using IT_API.DTOs;
using IT_API.Services;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Concurrent;
using System.Security.Cryptography;
using System.Text;

namespace IT_API.Controllers;

/// <summary>
/// Handles user registration and login, returning a JWT on success.
/// Users are stored in-memory (Northwind has no Users table).
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class AuthController : ControllerBase
{
    // Thread-safe in-memory user store: username → (hashedPassword, role)
    private static readonly ConcurrentDictionary<string, (string PasswordHash, string Role)> _users = new(
        StringComparer.OrdinalIgnoreCase);

    private readonly ITokenService _tokenService;
    private readonly IConfiguration _configuration;

    public AuthController(ITokenService tokenService, IConfiguration configuration)
    {
        _tokenService = tokenService;
        _configuration = configuration;
    }

    /// <summary>Register a new user account.</summary>
    [HttpPost("register")]
    [ProducesResponseType(typeof(ApiResponse<AuthResponse>), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status409Conflict)]
    public IActionResult Register([FromBody] RegisterRequest request)
    {
        if (_users.ContainsKey(request.Username))
            return Conflict(ApiResponse<object>.Fail("Username already exists.", 409));

        var hash = HashPassword(request.Password);
        _users[request.Username] = (hash, request.Role);

        var token = _tokenService.GenerateToken(request.Username, request.Role);
        var expirationMinutes = int.Parse(_configuration["JwtSettings:ExpirationMinutes"]!);
        var response = new AuthResponse(token, request.Username, request.Role,
            DateTime.UtcNow.AddMinutes(expirationMinutes));

        return StatusCode(StatusCodes.Status201Created,
            ApiResponse<AuthResponse>.Created(response, "Registration successful."));
    }

    /// <summary>Authenticate and receive a JWT token.</summary>
    [HttpPost("login")]
    [ProducesResponseType(typeof(ApiResponse<AuthResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status401Unauthorized)]
    public IActionResult Login([FromBody] LoginRequest request)
    {
        if (!_users.TryGetValue(request.Username, out var stored))
            return Unauthorized(ApiResponse<object>.Fail("Invalid username or password.", 401));

        if (!VerifyPassword(request.Password, stored.PasswordHash))
            return Unauthorized(ApiResponse<object>.Fail("Invalid username or password.", 401));

        var token = _tokenService.GenerateToken(request.Username, stored.Role);
        var expirationMinutes = int.Parse(_configuration["JwtSettings:ExpirationMinutes"]!);
        var response = new AuthResponse(token, request.Username, stored.Role,
            DateTime.UtcNow.AddMinutes(expirationMinutes));

        return Ok(ApiResponse<AuthResponse>.Ok(response, "Login successful."));
    }

    // ── Password helpers (HMACSHA256 — lightweight for learning purposes) ───

    private static string HashPassword(string password)
    {
        var bytes = SHA256.HashData(Encoding.UTF8.GetBytes(password));
        return Convert.ToHexString(bytes);
    }

    private static bool VerifyPassword(string password, string hash) =>
        HashPassword(password) == hash;
}
