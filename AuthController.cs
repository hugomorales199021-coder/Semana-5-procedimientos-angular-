using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    public record LoginRequest(string Email, string Password);

    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginRequest request)
    {
        // Validar contra base de datos (ejemplo simulado)
        if (request.Email != "admin@ejemplo.com" || request.Password != "Admin123*")
        {
            return Unauthorized(new { message = "Credenciales inválidas." });
        }

        // Regeneración de sesión: limpiar cualquier sesión previa
        await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);

        var claims = new List<Claim>
        {
            new Claim(ClaimTypes.Name, request.Email),
            new Claim(ClaimTypes.Role, "Admin"),
            new Claim("SessionId", Guid.NewGuid().ToString()) // ID único de sesión
        };

        var claimsIdentity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
        await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, new ClaimsPrincipal(claimsIdentity));

        return Ok(new { message = "Sesión iniciada correctamente", user = request.Email });
    }

    [Authorize]
    [HttpGet("check")]
    public IActionResult CheckSession()
    {
        return Ok(new { authenticated = true, user = User.Identity?.Name });
    }

    [Authorize]
    [HttpPost("logout")]
    public async Task<IActionResult> Logout()
    {
        await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        Response.Cookies.Delete("AppSessionCookie");
        return Ok(new { message = "Sesión cerrada" });
    }
}
