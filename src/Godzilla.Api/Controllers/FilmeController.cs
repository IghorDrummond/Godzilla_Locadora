using Godzilla.Api.Helper;
using Godzilla.Application.DTOs.Filmes;
using Godzilla.Application.Interfaces;
using Godzilla.Domain.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Godzilla.Api.Controllers
{
    [ApiController]
    [Authorize]
    [Route("api/v1/[controller]")]
    public class FilmeController : ControllerBase
    {
        private readonly IFilmeService _filmeService;

        public FilmeController(IFilmeService filmeService)
        {
            this._filmeService = filmeService;
        }

        [AllowAnonymous]
        [HttpGet("{pagina:int:min(1)}")]
        public async Task<ActionResult> GetAsync([FromRoute] int pagina = 1)
        {
            return Ok(Resturned.Ret(await this._filmeService.GetAllAsync(pagina)));
        }

        [AllowAnonymous]
        [HttpGet("{id:Guid}")]
        public async Task<ActionResult> GetFilmAesync([FromRoute]Guid id)
        {
            var filme = await this._filmeService.GetByIdAsync(id);

            if(filme is null) return NotFound(Resturned.Ret(dados: null, status: 404, message: "Filme não encontrado."));

            return Ok(Resturned.Ret(filme));
        }

        [AllowAnonymous]
        [HttpGet("/locadora/godzilla/{pesquisa:maxlength(150)}/{pagina:int:min(1)?}")]
        public async Task<ActionResult> GetSearchAsync([FromRoute]string pesquisa, [FromRoute]int pagina = 1)
        {
            var filme = await this._filmeService.GetSearchAsync(pesquisa, pagina);

            if(filme is null) return NotFound(Resturned.Ret(null, $"Filme {pesquisa} não existe.", 404));

            return Ok(Resturned.Ret(filme));
        }

        [Authorize(Roles = nameof(PermissaoUsuario.Admin))]
        [HttpPost]
        public async Task<ActionResult> PostAsync([FromBody]FilmesPostDto filme)
        {
            var filmeNovo = await this._filmeService.AddAsync(filme, UsuarioLogadoHelper.ObterPerfil(User));

            if(filmeNovo is null) return StatusCode(403, Resturned.Ret(null, "Não foi possível criar um filme.", 403));

            return Ok(Resturned.Ret(filmeNovo));
        }

        [Authorize(Roles = nameof(PermissaoUsuario.Admin))]
        [HttpPut]
        public async Task<ActionResult> PutAsync([FromBody] FilmesPutDto filmesPutDto)
        {
            var filme = await this._filmeService.UpdateAsync(filmesPutDto, UsuarioLogadoHelper.ObterPerfil(User));

            if(filme is null) return NotFound(Resturned.Ret(null, "Filme não encontrado.", 404));

            return Ok(Resturned.Ret(filme));
        }

        [Authorize(Roles = nameof(PermissaoUsuario.Admin))]
        [HttpDelete("{id:Guid}")]
        public async Task<ActionResult> DeleteAsync([FromRoute]Guid id)
        {
            var filme = await this._filmeService.DeleteAsync(id, UsuarioLogadoHelper.ObterPerfil(User));

            if(filme is null) return NotFound(Resturned.Ret(null, "Filme não encontrado.", 404));

            return Ok(Resturned.Ret(filme));
        }
     }
}
