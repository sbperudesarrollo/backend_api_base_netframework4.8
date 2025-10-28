
using System.Collections.Generic;
using System.Threading.Tasks;
using Domain;

namespace BusinessLogic.Contracts
{
    public interface IUsuarioService
    {
        Task<UsuarioListarDto> LoginAsync(LoginDto dto);
        Task<UsuarioListarDto> LoginWithGoogleAsync(GoogleLoginDto dto);
        Task<IReadOnlyList<UsuarioListarDto>> GetAllAsync();
        Task<UsuarioListarDto> GetByIdAsync(int id);
        Task<IReadOnlyList<Rol>> GetRolesAsync();
        Task CreateAsync(UsuarioDto dto);
        Task UpdateAsync(UsuarioUpdateDto dto);
        Task DeleteAsync(int idUsuario);
    }
}
