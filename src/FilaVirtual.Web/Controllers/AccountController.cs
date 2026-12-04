using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using FilaVirtual.Application.DTOs.Requests;
using FilaVirtual.Application.DTOs.Responses;

namespace FilaVirtual.Web.Controllers;

/// <summary>
/// Controller responsável pela autenticação de funcionários via JWT.
/// </summary>
/// <remarks>
/// Endpoint: POST /api/account/login
/// Valida credenciais e retorna token JWT para consumo administrativo.
/// </remarks>
[ApiController]
[Route("api/[controller]")]
public class AccountController : ControllerBase
{
    private readonly UserManager<IdentityUser> _userManager;
    private readonly SignInManager<IdentityUser> _signInManager;
    private readonly IConfiguration _configuration;

    /// <summary>
    /// Inicializa uma nova instância de <see cref="AccountController"/>.
    /// </summary>
    /// <param name="userManager">Gerenciador de usuários do ASP.NET Core Identity.</param>
    /// <param name="signInManager">Gerenciador de login do ASP.NET Core Identity.</param>
    /// <param name="configuration">Configurações da aplicação (incluindo JWT).</param>
    public AccountController(
        UserManager<IdentityUser> userManager,
        SignInManager<IdentityUser> signInManager,
        IConfiguration configuration)
    {
        _userManager = userManager;
        _signInManager = signInManager;
        _configuration = configuration;
    }

    /// <summary>
    /// Autentica um funcionário e retorna um token JWT.
    /// </summary>
    /// <param name="request">Credenciais de login.</param>
    /// <param name="cancellationToken">Token de cancelamento.</param>
    /// <returns>Token JWT válido por 8 horas.</returns>
    /// <response code="200">Autenticação bem-sucedida.</response>
    /// <response code="401">Credenciais inválidas.</response>
    [HttpPost("login")]
    [ProducesResponseType(typeof(LoginResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<LoginResponse>> Login(
        [FromBody] LoginRequest request,
        CancellationToken cancellationToken = default)
    {
        var user = await _userManager.FindByNameAsync(request.Username);

        if (user is null)
        {
            return Unauthorized(new { message = "Credenciais inválidas." });
        }

        var result = await _signInManager.CheckPasswordSignInAsync(user, request.Password, lockoutOnFailure: true);

        if (!result.Succeeded)
        {
            return Unauthorized(new { message = "Credenciais inválidas." });
        }

        var token = GenerateJwtToken(user);

        return Ok(new LoginResponse
        {
            Token = token,
            Username = user.UserName!,
            ExpiresAt = DateTime.UtcNow.AddHours(8)
        });
    }

    /// <summary>
    /// Gera um token JWT para o usuário autenticado.
    /// </summary>
    /// <param name="user">Usuário autenticado.</param>
    /// <returns>Token JWT como string.</returns>
    private string GenerateJwtToken(IdentityUser user)
    {
        var jwtSettings = _configuration.GetSection("Jwt");
        var secretKey = jwtSettings["Secret"]!;
        var issuer = jwtSettings["Issuer"]!;
        var audience = jwtSettings["Audience"]!;

        var securityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secretKey));
        var credentials = new SigningCredentials(securityKey, SecurityAlgorithms.HmacSha256);

        var claims = new[]
        {
            new Claim(JwtRegisteredClaimNames.Sub, user.Id),
            new Claim(JwtRegisteredClaimNames.Email, user.Email ?? string.Empty),
            new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
            new Claim(ClaimTypes.Name, user.UserName!),
            new Claim(ClaimTypes.Role, "Funcionario")
        };

        var token = new JwtSecurityToken(
            issuer: issuer,
            audience: audience,
            claims: claims,
            expires: DateTime.UtcNow.AddHours(8),
            signingCredentials: credentials
        );

        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}
