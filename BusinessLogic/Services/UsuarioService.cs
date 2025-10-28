using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Net.Http;
using System.Threading.Tasks;
using BusinessLogic.Contracts;
using DataAccess;
using DataAccess.Contracts;
using Domain;
using Newtonsoft.Json;

namespace BusinessLogic.Services
{
    public class UsuarioService : IUsuarioService
    {
        private readonly IUsuarioRepository _repository;
        private static readonly HttpClient GoogleHttpClient = new HttpClient();

        public UsuarioService()
            : this(new UsuarioRepository())
        {
        }

        public UsuarioService(IUsuarioRepository repository)
        {
            _repository = repository ?? throw new ArgumentNullException(nameof(repository));
        }

        public async Task<UsuarioListarDto> LoginAsync(LoginDto dto)
        {
            ValidateLogin(dto);

            var usuarios = await _repository.GetLoginAsync(dto).ConfigureAwait(false);
            var usuario = usuarios?.FirstOrDefault();

            if (usuario == null)
            {
                throw new UnauthorizedAccessException("Credenciales inválidas.");
            }

            return usuario;
        }

        public async Task<UsuarioListarDto> LoginWithGoogleAsync(GoogleLoginDto dto)
        {
            try
            {
                ValidateGoogleLogin(dto);

                var tokenInfo = await ValidateGoogleTokenAsync(dto.idToken).ConfigureAwait(false);
                var usuarios = await _repository.GetUsuariosAsync().ConfigureAwait(false);
                var usuario = usuarios?.FirstOrDefault(u => string.Equals(u.email, tokenInfo.Email, StringComparison.OrdinalIgnoreCase));

                if (usuario == null)
                {
                    throw new UnauthorizedAccessException("Usuario no autorizado para acceder con Google.");
                }

                return usuario;
            }
            catch(Exception e)
            {
                throw;
            }
           
        }

        public Task<IReadOnlyList<UsuarioListarDto>> GetAllAsync()
        {
            return _repository.GetUsuariosAsync();
        }

        public async Task<UsuarioListarDto> GetByIdAsync(int id)
        {
            if (id <= 0)
            {
                throw new ArgumentException("Id inválido.", nameof(id));
            }

            var usuario = await _repository.GetUsuarioByIdAsync(id).ConfigureAwait(false);

            if (usuario == null)
            {
                throw new KeyNotFoundException("Usuario no encontrado.");
            }

            return usuario;
        }

        public Task<IReadOnlyList<Rol>> GetRolesAsync()
        {
            return _repository.GetRolesAsync();
        }

        public async Task CreateAsync(UsuarioDto dto)
        {
            ValidateUsuario(dto);

            dto.contrasenia = string.IsNullOrWhiteSpace(dto.contrasenia)
                ? "123456"
                : dto.contrasenia;

            await _repository.InsertUsuarioAsync(dto).ConfigureAwait(false);
        }

        public async Task UpdateAsync(UsuarioUpdateDto dto)
        {
            if (dto == null)
            {
                throw new ArgumentNullException(nameof(dto));
            }

            if (dto.idUsuario <= 0)
            {
                throw new ArgumentException("Id inválido para actualización.", nameof(dto.idUsuario));
            }

            ValidateUsuario(dto);

            if (string.IsNullOrWhiteSpace(dto.contrasenia))
            {
                throw new ArgumentException("La contraseña es obligatoria para actualizar el usuario.");
            }

            await _repository.UpdateUsuarioAsync(dto).ConfigureAwait(false);
        }

        public async Task DeleteAsync(int idUsuario)
        {
            if (idUsuario <= 0)
            {
                throw new ArgumentException("Id inválido.", nameof(idUsuario));
            }

            await _repository.DeleteUsuarioAsync(idUsuario).ConfigureAwait(false);
        }

        private static void ValidateGoogleLogin(GoogleLoginDto dto)
        {
            if (dto == null)
            {
                throw new ArgumentNullException(nameof(dto), "El objeto login de Google no puede ser nulo.");
            }

            if (string.IsNullOrWhiteSpace(dto.idToken))
            {
                throw new ArgumentException("El token de Google es obligatorio.", nameof(dto.idToken));
            }
        }

        private static async Task<GoogleTokenInfo> ValidateGoogleTokenAsync(string idToken)
        {
            var response = await GoogleHttpClient.GetAsync("https://oauth2.googleapis.com/tokeninfo?id_token=" + Uri.EscapeDataString(idToken)).ConfigureAwait(false);

            if (!response.IsSuccessStatusCode)
            {
                throw new UnauthorizedAccessException("Token de Google invalido.");
            }

            var payload = await response.Content.ReadAsStringAsync().ConfigureAwait(false);

            if (string.IsNullOrWhiteSpace(payload))
            {
                throw new UnauthorizedAccessException("Token de Google invalido.");
            }

            var tokenInfo = JsonConvert.DeserializeObject<GoogleTokenInfo>(payload);

            if (tokenInfo == null || string.IsNullOrWhiteSpace(tokenInfo.Email))
            {
                throw new UnauthorizedAccessException("Token de Google invalido.");
            }

            var clientId = ConfigurationManager.AppSettings["GOOGLE_CLIENT_ID"];

            if (string.IsNullOrWhiteSpace(clientId))
            {
                throw new InvalidOperationException("Configuracion de Google no disponible.");
            }

            if (!string.Equals(tokenInfo.Audience, clientId, StringComparison.Ordinal))
            {
                throw new UnauthorizedAccessException("Token de Google invalido.");
            }

            if (!tokenInfo.IsEmailVerified)
            {
                throw new UnauthorizedAccessException("Cuenta de Google no verificada.");
            }

            return tokenInfo;
        }

        private static void ValidateLogin(LoginDto dto)
        {
            if (dto == null)
            {
                throw new ArgumentNullException(nameof(dto), "El objeto login no puede ser nulo.");
            }

            if (string.IsNullOrWhiteSpace(dto.email))
            {
                throw new ArgumentException("El email es obligatorio.", nameof(dto.email));
            }

            if (string.IsNullOrWhiteSpace(dto.password))
            {
                throw new ArgumentException("La contraseña es obligatoria.", nameof(dto.password));
            }
        }

        private static void ValidateUsuario(UsuarioDto dto)
        {
            if (dto == null)
            {
                throw new ArgumentNullException(nameof(dto));
            }

            if (string.IsNullOrWhiteSpace(dto.usuario))
            {
                throw new ArgumentException("El nombre de usuario es obligatorio.", nameof(dto.usuario));
            }

            if (string.IsNullOrWhiteSpace(dto.email))
            {
                throw new ArgumentException("El email es obligatorio.", nameof(dto.email));
            }

            if (!dto.idRolUsuario.HasValue || dto.idRolUsuario <= 0)
            {
                throw new ArgumentException("Debe asignar un rol válido.", nameof(dto.idRolUsuario));
            }
        }
    }
}
