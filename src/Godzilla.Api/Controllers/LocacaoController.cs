using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Godzilla.Application.Interfaces;
using Godzilla.Application.DTOs.Locacao;
using Godzilla.Api.Helper;
using Godzilla.Domain.Enums;

namespace Godzilla.Api.Controllers
{
    [ApiController]
    [Authorize]
    [Route("api/v1/[controller]")]
    public class LocacaoController : ControllerBase
    {
        private readonly ILocacaoService _locacaoService;

        public LocacaoController(ILocacaoService locacaoService)
        {
            this._locacaoService = locacaoService;
        }

        [Authorize(Roles = nameof(PermissaoUsuario.Admin))]
        [HttpGet("{pagina:int:min(1)}")]
        public async Task<ActionResult> GetAsync([FromRoute]int pagina = 1)
        {
            return Ok(Resturned.Ret(await this._locacaoService.GetAllAsync(pagina)));
        }

        [HttpGet("{id:Guid}")]
        public async Task<ActionResult> GetByIdAsync([FromRoute]Guid id)
        {
            var locacao = await this._locacaoService.GetByIdAsync(id);

            if(locacao is null) return NotFound(Resturned.Ret(null, "Locação não foi encontrado.", 404));

            if(UsuarioLogadoHelper.ObterPerfil(User) != PermissaoUsuario.Admin && locacao.UsuarioId != UsuarioLogadoHelper.ObterId(User))
                return StatusCode(401, Resturned.Ret(null, "Locação não pertence ao usuário.", 401));

            return Ok(Resturned.Ret(locacao));
        }

        [HttpPost("/godzilla")]
        public async Task<ActionResult> AlugarAsync([FromBody] LocacaoPostDto locacaoPostDto)
        {
            locacaoPostDto.UsuarioId = UsuarioLogadoHelper.ObterId(User);

            var locacao = await this._locacaoService.AlugarAsync(locacaoPostDto);

            return Ok(Resturned.Ret(locacao));
        }

        [HttpPut("/devolver")]
        public async Task<ActionResult> DevolverAsync([FromBody]LocacaoPutDto locacaoPutDto)
        {
            var locacao = await this._locacaoService.DevolverAsync(locacaoPutDto, UsuarioLogadoHelper.ObterId(User), UsuarioLogadoHelper.ObterPerfil(User));

            if(locacao is null) return NotFound(Resturned.Ret(null, $"Locação {locacaoPutDto.LocacaoId} não existe no sistema.", 404));

            return Ok(Resturned.Ret(locacao));
        }
    }
}
