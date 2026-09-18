using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Godzilla.Application.DTOs.Usuario;
using Godzilla.Application.Interfaces;
using Godzilla.Domain.Account;
using Godzilla.Domain.Enums;
using Godzilla.Api.Helper;

namespace Godzilla.Api.Controllers
{
    [ApiController]
    [Authorize]
    [Route("api/v1/[controller]")]
    public class UsuarioController : ControllerBase
    {
        private readonly IUsuarioService _usuarioService;
        private readonly IAuthenticate _authenticate;

        public UsuarioController(IUsuarioService usuarioService, IAuthenticate authenticate)
        {
            this._usuarioService = usuarioService;
            this._authenticate   = authenticate;
        }

        [AllowAnonymous]
        [HttpPost]
        public async Task<ActionResult> CreateAsync([FromBody] UsuarioPostDto usuarioPostDto)
        {
            PermissaoUsuario? perfilSolicitante = UsuarioLogadoHelper.EstaAutenticado(User)
                ? UsuarioLogadoHelper.ObterPerfil(User)
                : null;

            var usuario = await this._usuarioService.AddAsync(usuarioPostDto, perfilSolicitante);

            var token = this._authenticate.GenerateToken(usuario.UsuarioId, usuario.Email ?? string.Empty, usuario.Perfil);

            return Ok(Resturned.Ret(dados: new
            {
                usuario = new {
                        usuarioId = usuario.UsuarioId,
                        email     = usuario.Email,
                        nome      = usuario.Nome,
                        perfil    = usuario.Perfil
                    },
                token = token
            }));
        }

        [Authorize(Roles = nameof(PermissaoUsuario.Admin))]
        [HttpGet("{pagina:int:min(1)}")]
        public async Task<ActionResult> GetAsync([FromRoute]int pagina = 1)
        {
            return Ok(Resturned.Ret(await this._usuarioService.GetAllAsync(pagina)));
        }

        [HttpGet("{id:Guid}")]
        public async Task<ActionResult> GetByIdAsync([FromRoute]Guid id)
        {
            if(UsuarioLogadoHelper.ObterPerfil(User) != PermissaoUsuario.Admin && UsuarioLogadoHelper.ObterId(User) != id)
                return StatusCode(401, Resturned.Ret(message: "Usuário só pode consultar a própria conta.", status: 401));

            var usuario = await this._usuarioService.GetByIdAsync(id);

            if(usuario is null)
                return NotFound(Resturned.Ret(message: "Usuário não existe.", status: 404));

            return Ok(Resturned.Ret(usuario));
        }

        [HttpPut]
        public async Task<ActionResult> PutAsync([FromBody] UsuarioPutDto usuarioPutDto)
        {
            var usuario = await this._usuarioService.UpdateAsync(usuarioPutDto, UsuarioLogadoHelper.ObterId(User), UsuarioLogadoHelper.ObterPerfil(User));

            if(usuario is null) return NotFound(Resturned.Ret(message: "Usuário não localizado.", status: 404));

            return Ok(Resturned.Ret(usuario));
        }

        [HttpDelete("{id:Guid}")]
        public async Task<ActionResult> DeleteAsync([FromRoute]Guid id)
        {
            var usuario = await this._usuarioService.DeleteAsync(id, UsuarioLogadoHelper.ObterId(User), UsuarioLogadoHelper.ObterPerfil(User));

            if(usuario is null) return NotFound(Resturned.Ret(message: "Usuário não localizado.", status: 404));

            return Ok(Resturned.Ret(usuario));
        }
    }
}
