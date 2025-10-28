using Backend_API_Proyecto.Filters;
using Backend_API_Proyecto.Security;
using BusinessLogic.Contracts;
using BusinessLogic.Services;
using Domain;
using System;
using System.Net;
using System.Threading;
using System.Threading.Tasks;
using System.Web.Http;

namespace Backend_API_Proyecto.Controllers
{
    /// <summary>
    /// login controller class for authenticate users
    /// </summary>
    [AllowAnonymous]
    [RoutePrefix("api/login")]
    [LogAction]
    public class LoginController : ApiController
    {
        private readonly IUsuarioService _usuarioService;

        public LoginController()
            : this(new UsuarioService())
        {
        }

        public LoginController(IUsuarioService usuarioService)
        {
            _usuarioService = usuarioService;
        }

        [HttpGet]
        [Route("echoping")]
        public IHttpActionResult EchoPing()
        {
            return Ok(new
            {
                status = 0,
                message_error = "echoping HttpGet"
            });
        }

        [HttpGet]
        [Route("echouser")]
        public IHttpActionResult EchoUser()
        {
            var identity = Thread.CurrentPrincipal.Identity;
            return Ok($" IPrincipal-user: {identity.Name} - IsAuthenticated: {identity.IsAuthenticated}");
        }

        [HttpPost]
        [Route("authenticate")]
        public async Task<IHttpActionResult> Authenticate([FromBody] LoginDto request)
        {
            if (request == null)
            {
                return Content(HttpStatusCode.BadRequest, new { status = 0, message_error = "Body requerido." });
            }

            try
            {
                var user = await _usuarioService.LoginAsync(request).ConfigureAwait(false);

                if (user != null && user.idRolUsuario == 22)
                {
                    return Content(HttpStatusCode.OK, new
                    {
                        status = 0,
                        message_error = "Usted no tiene asignado autorizacion para acceder. Comuniquese con el Administrador si desea acceder."
                    });
                }

                var token = TokenGenerator.GenerateTokenJwt(user, user.Rol);

                return Ok(new
                {
                    user_id = user.idUsuario,
                    status = 1,
                    token,
                    user
                });
            }
            catch (UnauthorizedAccessException)
            {
                return Content(HttpStatusCode.Unauthorized, new
                {
                    status = 0,
                    message_error = "Credenciales invalidas o acceso denegado."
                });
            }
            catch (ArgumentException ex)
            {
                return Content(HttpStatusCode.BadRequest, new
                {
                    status = 0,
                    message_error = ex.Message
                });
            }
            catch (Exception)
            {
                return Content(HttpStatusCode.InternalServerError, new
                {
                    status = 0,
                    message_error = "Ocurrio un error inesperado."
                });
            }
        }

        [HttpPost]
        [Route("google")]
        public async Task<IHttpActionResult> AuthenticateWithGoogle([FromBody] GoogleLoginDto request)
        {
            if (request == null)
            {
                return Content(HttpStatusCode.BadRequest, new { status = 0, message_error = "Body requerido." });
            }

            try
            {
                var user = await _usuarioService.LoginWithGoogleAsync(request).ConfigureAwait(false);

                if (user != null && user.idRolUsuario == 22)
                {
                    return Content(HttpStatusCode.OK, new
                    {
                        status = 0,
                        message_error = "Usted no tiene asignado autorizacion para acceder. Comuniquese con el Administrador si desea acceder."
                    });
                }

                var token = TokenGenerator.GenerateTokenJwt(user, user.Rol);

                return Ok(new
                {
                    user_id = user.idUsuario,
                    status = 1,
                    token,
                    user
                });
            }
            catch (ArgumentException ex)
            {
                return Content(HttpStatusCode.BadRequest, new
                {
                    status = 0,
                    message_error = ex.Message
                });
            }
            catch (UnauthorizedAccessException ex)
            {
                return Content(HttpStatusCode.Unauthorized, new
                {
                    status = 0,
                    message_error = ex.Message
                });
            }
            catch (InvalidOperationException ex)
            {
                return Content(HttpStatusCode.InternalServerError, new
                {
                    status = 0,
                    message_error = ex.Message
                });
            }
            catch (Exception)
            {
                return Content(HttpStatusCode.InternalServerError, new
                {
                    status = 0,
                    message_error = "Ocurrio un error inesperado."
                });
            }
        }
    }
}
