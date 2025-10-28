using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Threading.Tasks;
using DataAccess.Contracts;
using DataAccess.Infrastructure;
using Domain;

namespace DataAccess
{
    public class UsuarioRepository : IUsuarioRepository
    {
        private static readonly log4net.ILog Logger = log4net.LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);
        private readonly ISqlConnectionFactory _connectionFactory;

        public UsuarioRepository()
            : this(new SqlConnectionFactory())
        {
        }

        public UsuarioRepository(ISqlConnectionFactory connectionFactory)
        {
            if (connectionFactory == null)
            {
                throw new ArgumentNullException("connectionFactory");
            }

            _connectionFactory = connectionFactory;
        }

        public async Task<IReadOnlyList<UsuarioListarDto>> GetLoginAsync(LoginDto dto)
        {
            var usuarios = new List<UsuarioListarDto>();

            try
            {
                using (var connection = _connectionFactory.CreateConnection())
                using (var command = CreateStoredProcedure(connection, "[PRUEBA].[sp_GetLogin]"))
                {
                    command.Parameters.Add("@email", SqlDbType.VarChar, 150).Value = dto.email ?? string.Empty;
                    command.Parameters.Add("@contrasenia", SqlDbType.VarChar, 150).Value = dto.password ?? string.Empty;

                    await connection.OpenAsync().ConfigureAwait(false);
                    using (var reader = await command.ExecuteReaderAsync().ConfigureAwait(false))
                    {
                        while (await reader.ReadAsync().ConfigureAwait(false))
                        {
                            usuarios.Add(MapUsuario(reader));
                        }
                    }
                }

                return usuarios;
            }
            catch (Exception ex)
            {
                Logger.Error("Error al obtener las credenciales del usuario.", ex);
                throw;
            }
        }

        public async Task<IReadOnlyList<UsuarioListarDto>> GetUsuariosAsync()
        {
            var usuarios = new List<UsuarioListarDto>();

            try
            {
                using (var connection = _connectionFactory.CreateConnection())
                using (var command = CreateStoredProcedure(connection, "[PRUEBA].[sp_GetUsuario]"))
                {
                    await connection.OpenAsync().ConfigureAwait(false);
                    using (var reader = await command.ExecuteReaderAsync().ConfigureAwait(false))
                    {
                        while (await reader.ReadAsync().ConfigureAwait(false))
                        {
                            usuarios.Add(MapUsuario(reader));
                        }
                    }
                }

                return usuarios;
            }
            catch (Exception ex)
            {
                Logger.Error("Error al obtener la lista de usuarios.", ex);
                throw;
            }
        }

        public async Task<UsuarioListarDto> GetUsuarioByIdAsync(int id)
        {
            try
            {
                var usuarios = await GetUsuariosAsync().ConfigureAwait(false);
                return usuarios.FirstOrDefault(usuario => usuario.idUsuario == id);
            }
            catch (Exception ex)
            {
                Logger.Error(string.Format("Error al obtener el usuario con id {0}.", id), ex);
                throw;
            }
        }

        public async Task<IReadOnlyList<Rol>> GetRolesAsync()
        {
            var roles = new List<Rol>();

            try
            {
                using (var connection = _connectionFactory.CreateConnection())
                using (var command = CreateStoredProcedure(connection, "[PRUEBA].[sp_GetRol]"))
                {
                    await connection.OpenAsync().ConfigureAwait(false);
                    using (var reader = await command.ExecuteReaderAsync().ConfigureAwait(false))
                    {
                        while (await reader.ReadAsync().ConfigureAwait(false))
                        {
                            roles.Add(MapRol(reader));
                        }
                    }
                }

                return roles;
            }
            catch (Exception ex)
            {
                Logger.Error("Error al obtener la lista de roles.", ex);
                throw;
            }
        }

        public async Task InsertUsuarioAsync(UsuarioDto dto)
        {
            try
            {
                using (var connection = _connectionFactory.CreateConnection())
                using (var command = CreateStoredProcedure(connection, "[PRUEBA].[sp_InsertUsuario]"))
                {
                    command.Parameters.Add("@usuario", SqlDbType.VarChar, 150).Value = dto.usuario;
                    command.Parameters.Add("@contrasenia", SqlDbType.VarChar, 150).Value = dto.contrasenia ?? string.Empty;
                    command.Parameters.Add("@nombres", SqlDbType.VarChar, 150).Value = dto.nombres;
                    command.Parameters.Add("@apellidos", SqlDbType.VarChar, 150).Value = dto.apellidos;
                    command.Parameters.Add("@email", SqlDbType.VarChar, 150).Value = dto.email;
                    command.Parameters.Add("@telefono", SqlDbType.Int).Value = dto.telefono.HasValue ? (object)dto.telefono.Value : DBNull.Value;
                    command.Parameters.Add("@idRolUsuario", SqlDbType.Int).Value = dto.idRolUsuario.HasValue ? (object)dto.idRolUsuario.Value : DBNull.Value;

                    await connection.OpenAsync().ConfigureAwait(false);
                    await command.ExecuteNonQueryAsync().ConfigureAwait(false);
                }
            }
            catch (Exception ex)
            {
                Logger.Error("Error al insertar un usuario.", ex);
                throw;
            }
        }

        public async Task UpdateUsuarioAsync(UsuarioUpdateDto dto)
        {
            try
            {
                using (var connection = _connectionFactory.CreateConnection())
                using (var command = CreateStoredProcedure(connection, "[PRUEBA].[sp_UpdateUsuario]"))
                {
                    command.Parameters.Add("@idUsuario", SqlDbType.Int).Value = dto.idUsuario;
                    command.Parameters.Add("@usuario", SqlDbType.VarChar, 150).Value = dto.usuario;
                    command.Parameters.Add("@contrasenia", SqlDbType.VarChar, 150).Value = dto.contrasenia ?? string.Empty;
                    command.Parameters.Add("@nombres", SqlDbType.VarChar, 150).Value = dto.nombres;
                    command.Parameters.Add("@apellidos", SqlDbType.VarChar, 150).Value = dto.apellidos;
                    command.Parameters.Add("@email", SqlDbType.VarChar, 150).Value = dto.email;
                    command.Parameters.Add("@telefono", SqlDbType.Int).Value = dto.telefono.HasValue ? (object)dto.telefono.Value : DBNull.Value;
                    command.Parameters.Add("@idRolUsuario", SqlDbType.Int).Value = dto.idRolUsuario.HasValue ? (object)dto.idRolUsuario.Value : DBNull.Value;

                    await connection.OpenAsync().ConfigureAwait(false);
                    await command.ExecuteNonQueryAsync().ConfigureAwait(false);
                }
            }
            catch (Exception ex)
            {
                Logger.Error(string.Format("Error al actualizar el usuario con id {0}.", dto.idUsuario), ex);
                throw;
            }
        }

        public async Task DeleteUsuarioAsync(int idUsuario)
        {
            try
            {
                using (var connection = _connectionFactory.CreateConnection())
                using (var command = CreateStoredProcedure(connection, "[PRUEBA].[sp_DeleteUsuario]"))
                {
                    command.Parameters.Add("@idUsuario", SqlDbType.Int).Value = idUsuario;

                    await connection.OpenAsync().ConfigureAwait(false);
                    await command.ExecuteNonQueryAsync().ConfigureAwait(false);
                }
            }
            catch (Exception ex)
            {
                Logger.Error(string.Format("Error al eliminar el usuario con id {0}.", idUsuario), ex);
                throw;
            }
        }

        private static SqlCommand CreateStoredProcedure(SqlConnection connection, string storedProcedure)
        {
            var command = connection.CreateCommand();
            command.CommandType = CommandType.StoredProcedure;
            command.CommandText = storedProcedure;
            return command;
        }

        private static UsuarioListarDto MapUsuario(SqlDataReader reader)
        {
            return new UsuarioListarDto
            {
                idUsuario = reader.IsDBNull(0) ? 0 : Convert.ToInt32(reader.GetValue(0)),
                usuario = reader.IsDBNull(1) ? string.Empty : reader.GetString(1),
                nombres = reader.IsDBNull(2) ? string.Empty : reader.GetString(2),
                apellidos = reader.IsDBNull(3) ? string.Empty : reader.GetString(3),
                email = reader.IsDBNull(4) ? string.Empty : reader.GetString(4),
                telefono = reader.IsDBNull(5) ? (int?)null : Convert.ToInt32(reader.GetValue(5)),
                idRolUsuario = reader.IsDBNull(6) ? 0 : Convert.ToInt32(reader.GetValue(6)),
                Rol = reader.IsDBNull(7) ? string.Empty : reader.GetString(7)
            };
        }

        private static Rol MapRol(SqlDataReader reader)
        {
            return new Rol
            {
                idRolUsuario = reader.IsDBNull(0) ? 0 : Convert.ToInt32(reader.GetValue(0)),
                rol = reader.IsDBNull(1) ? string.Empty : reader.GetString(1)
            };
        }
    }
}
