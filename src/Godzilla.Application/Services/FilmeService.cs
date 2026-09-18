using Godzilla.Application.DTOs.Filmes;
using Godzilla.Application.Interfaces;
using Godzilla.Domain.Interfaces;
using Godzilla.Domain.Entities;
using Godzilla.Domain.Enums;
using Godzilla.Domain.Exceptions;
using FilmeEntity = Godzilla.Domain.Entities.Filmes;

namespace Godzilla.Application.Services
{
    public class FilmeService : IFilmeService
    {
        private readonly IFilmesRepository _filmeRepository;

        public FilmeService(IFilmesRepository filmesRepository)
        {
            this._filmeRepository = filmesRepository;
        }

        public async Task<FilmesGetDto?> GetByIdAsync(Guid id)
        {
            var filme =  await this._filmeRepository.GetByIdAsync(id);

            if(filme == null) return null;

            return Converter(filme);
        }

        public async Task<IEnumerable<FilmesGetDto>?> GetSearchAsync(string title, int pagina = 1)
        {
            var filme = await this._filmeRepository.GetSearchAsync(title, pagina);

            if(filme is null) return null;

            return filme.Select(Converter);
        }

        public async Task<IEnumerable<FilmesGetDto>> GetAllAsync(int pagina = 1)
        {
            var filmesCompleto = await this._filmeRepository.GetAllAsync(pagina);

            return filmesCompleto.Select(Converter);
        }

        public async Task<FilmesGetDto> AddAsync(FilmesPostDto filmesPostDto, PermissaoUsuario perfilSolicitante)
        {
            GarantirAdministrador(perfilSolicitante);

            var filmeNovo = new Filmes
            {
                Titulo  = filmesPostDto.Titulo,
                Diretor = filmesPostDto.Diretor,
                Estoque = filmesPostDto.Estoque
            };

            var filmeDto = await this._filmeRepository.AddAsync(filmeNovo);

            return Converter(filmeDto);
        }

        public async Task<FilmesGetDto?> UpdateAsync(FilmesPutDto filmesPutDto, PermissaoUsuario perfilSolicitante)
        {
            GarantirAdministrador(perfilSolicitante);

            var filme = await this._filmeRepository.GetByIdAsync(filmesPutDto.FilmeId);

            if(filme is null) return null;

            filme.Titulo  = filmesPutDto.Titulo;
            filme.Diretor = filmesPutDto.Diretor;
            filme.Estoque = filmesPutDto.Estoque;

            var filmeAtt = await this._filmeRepository.UpdateAsync(filme);

            return Converter(filmeAtt);
        }
        
        public async Task<FilmesGetDto?> DeleteAsync(Guid id, PermissaoUsuario perfilSolicitante)
        {
            GarantirAdministrador(perfilSolicitante);

            var filme = await this._filmeRepository.DeleteAsync(id);

            if(filme is null) return null;

            return Converter(filme);
        }   

        public static FilmesGetDto Converter(FilmeEntity filme)
        {
            return new FilmesGetDto
            {
               FilmeId = filme.FilmeId,
               Titulo  = filme.Titulo,
               Diretor = filme.Diretor,
               Estoque = filme.Estoque 
            };
        }     

        private static void GarantirAdministrador(PermissaoUsuario perfilSolicitante)
        {
            if(perfilSolicitante != PermissaoUsuario.Admin)
                throw new RegraNegocioException("Apenas administradores podem gerenciar filmes.", 401);
        }
    }
}