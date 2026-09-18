using Godzilla.Application.DTOs.Locacao;
using Godzilla.Domain.Enums;

namespace Godzilla.Application.Interfaces
{
    public interface ILocacaoService
    {
        Task<LocacaoGetDto?> GetByIdAsync(Guid id);
        Task<IEnumerable<LocacaoGetDto>> GetAllAsync(int pagina = 1);
        Task<LocacaoGetDto> AlugarAsync(LocacaoPostDto locacaoPostDto);
        Task<LocacaoGetDto?> DevolverAsync(LocacaoPutDto locacaoPutDto, Guid solicitanteId, PermissaoUsuario perfilSolicitante);
    }
}
