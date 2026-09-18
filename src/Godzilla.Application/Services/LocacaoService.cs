using Godzilla.Application.DTOs.Locacao;
using Godzilla.Application.Interfaces;
using Godzilla.Domain.Interfaces;
using Godzilla.Domain.Exceptions;
using Godzilla.Domain.Enums;
using LocacaoEntity = Godzilla.Domain.Entities.Locacao;

namespace Godzilla.Application.Services
{
    public class LocacaoService : ILocacaoService
    {
        private readonly ILocacaoRepository _locacaoRepository;
        private readonly IFilmesRepository _filmeRepository;
        private readonly IUsuarioRepository _usuarioRepository;

        public LocacaoService(
            ILocacaoRepository locacaoRepository,
            IFilmesRepository filmeRepository,
            IUsuarioRepository usuarioRepository)
        {
            this._locacaoRepository  = locacaoRepository;
            this._filmeRepository    = filmeRepository;
            this._usuarioRepository  = usuarioRepository;
        }

        public async Task<LocacaoGetDto?> GetByIdAsync(Guid id)
        {
            var locacao = await this._locacaoRepository.GetByIdAsync(id);

            if(locacao is null) return null;

            return Converter(locacao);
        }

        public async Task<IEnumerable<LocacaoGetDto>> GetAllAsync(int pagina = 1)
        {
            var locacoes = await this._locacaoRepository.GetAllAsync(pagina);

            return locacoes.Select(Converter);
        }

        public async Task<LocacaoGetDto> AlugarAsync(LocacaoPostDto locacaoPostDto)
        {
            if(locacaoPostDto.DataAluguel > DateTime.UtcNow || Math.Abs((locacaoPostDto.DataAluguel - DateTime.UtcNow).Days) > 30)
                throw new RegraNegocioException("Data de aluguel incorreta. Permitido na data de hoje até 30 dias antes.");

            var usuario = await this._usuarioRepository.GetByIdAsync(locacaoPostDto.UsuarioId);

            if(usuario is null)
                throw new RegraNegocioException("Usuário não encontrado.", 404);

            var filme = await this._filmeRepository.GetByIdAsync(locacaoPostDto.FilmeId);

            if(filme is null)
                throw new RegraNegocioException("Filme não encontrado.", 404);

            if(await this._locacaoRepository.PossuiLocacaoAtivaAsync(locacaoPostDto.UsuarioId))
                throw new RegraNegocioException("Cliente já possui uma locação ativa.", 403);

            filme.BaixaEstoque();

            var locacao = new LocacaoEntity
            {
                UsuarioId   = locacaoPostDto.UsuarioId,
                FilmeId     = locacaoPostDto.FilmeId,
                DataAluguel = locacaoPostDto.DataAluguel 
            };

            var locacaoNova = await this._locacaoRepository.AddAsync(locacao);

            return Converter(locacaoNova);
        }

        public async Task<LocacaoGetDto?> DevolverAsync(LocacaoPutDto locacaoPutDto, Guid solicitanteId, PermissaoUsuario perfilSolicitante)
        {
            var locacao = await this._locacaoRepository.GetByIdAsync(locacaoPutDto.LocacaoId);

            if(locacao is null) return null;

            if(perfilSolicitante != PermissaoUsuario.Admin && locacao.UsuarioId != solicitanteId)
                throw new RegraNegocioException("Locação não pertence ao usuário.", 401);

            if(locacao.DataDevolucao is not null)
                throw new RegraNegocioException("Locação já foi devolvida.", 403);

            var filme = await this._filmeRepository.GetByIdAsync(locacao.FilmeId);

            if(filme is not null)
                filme.DevolucaoEstoque();

            locacao.DataDevolucao =  DateTime.UtcNow;

            var locacaoAtt = await this._locacaoRepository.UpdateAsync(locacao);

            return Converter(locacaoAtt);
        }

        private static LocacaoGetDto Converter(LocacaoEntity locacao)
        {
            return new LocacaoGetDto
            {
                LocacaoId     = locacao.LocacaoId,
                UsuarioId     = locacao.UsuarioId,
                FilmeId       = locacao.FilmeId,
                DataAluguel   = locacao.DataAluguel,
                DataDevolucao = locacao.DataDevolucao
            };
        }
    }
}
