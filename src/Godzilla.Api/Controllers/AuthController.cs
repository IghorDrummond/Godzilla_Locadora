using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Godzilla.Api.Helper;
using Godzilla.Application.DTOs.Usuario;
using Godzilla.Application.Interfaces;

namespace Godzilla.Api.Controllers
{
    [ApiController]
    [Route("api/v1/auth")]
    public class AuthController : ControllerBase
    {
        private readonly IUsuarioService _usuarioService;

        public AuthController(IUsuarioService usuarioService)
        {
            this._usuarioService = usuarioService;
        }

        [AllowAnonymous]
        [HttpPost("login")]
        public async Task<ActionResult> LoginAsync([FromBody] LoginDto loginDto)
        {
            var login = await this._usuarioService.AutenticarAsync(loginDto);

            return Ok(Resturned.Ret(login, "Autenticado com sucesso."));
        }
    }
}
