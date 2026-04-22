using integradora.Helpers;
using integradora.Models;
using integradora.Services;
using Microsoft.AspNetCore.Mvc;

namespace integradora.Controllers
{
  [ApiController]
  [Route("api/auth")]
  public class AuthController(AuthService authService, TokenProvider tokenProvider) : ControllerBase
  {
    [HttpPost("login")]
    public ActionResult Login([FromBody] Usuario usuarioLogin)
    {
      var usuario = authService.Login(usuarioLogin.Username, usuarioLogin.Password);

      if (usuario == null)
      {
        return Unauthorized("Credenciales inválidas");
      }

      var token = tokenProvider.GenerarToken(usuario);

      return Ok(new
      {
        token,
        rol = usuario.Rol
      });
    }
  }
}