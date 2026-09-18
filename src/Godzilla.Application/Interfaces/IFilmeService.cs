using Godzilla.Application.DTOs.Filmes;
using Godzilla.Domain.Entities;
using Godzilla.Domain.Enums;


namespace Godzilla.Application.Interfaces
{
    public interface IFilmeService
    {
        Task<FilmesGetDto?> GetByIdAsync(Guid id);
        Task<IEnumerable<FilmesGetDto>?> GetSearchAsync(string title, int pagina = 1);
        Task<IEnumerable<FilmesGetDto>> GetAllAsync(int pagina = 1);
        Task<FilmesGetDto> AddAsync(FilmesPostDto filmesPostDto, PermissaoUsuario perfilSolicitante);
        Task<FilmesGetDto?> UpdateAsync(FilmesPutDto filmesPutDto, PermissaoUsuario perfilSolicitante);
        Task<FilmesGetDto?> DeleteAsync(Guid id, PermissaoUsuario perfilSolicitante);     
    }
}