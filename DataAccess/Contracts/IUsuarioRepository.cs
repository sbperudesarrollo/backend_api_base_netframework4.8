using System.Collections.Generic;
using System.Threading.Tasks;
using Domain;

namespace DataAccess.Contracts
{
    public interface IUsuarioRepository
    {
        Task<IReadOnlyList<UsuarioListarDto>> GetLoginAsync(LoginDto dto);
        Task<IReadOnlyList<UsuarioListarDto>> GetUsuariosAsync();
        Task<UsuarioListarDto> GetUsuarioByIdAsync(int id);
        Task<IReadOnlyList<Rol>> GetRolesAsync();
        Task InsertUsuarioAsync(UsuarioDto dto);
        Task UpdateUsuarioAsync(UsuarioUpdateDto dto);
        Task DeleteUsuarioAsync(int idUsuario);
    }
}
