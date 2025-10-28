using Backend_API_Proyecto.Filters;
using BusinessLogic.Contracts;
using BusinessLogic.Services;
using Domain;
using System;
using System.Threading.Tasks;
using System.Web.Http;

namespace Backend_API_Proyecto.Controllers
{
    //[Authorize]
    [AllowAnonymous]
    [RoutePrefix("api/Usuario")]
    [LogAction]
    public class UsuariosController : ApiController
    {
        private readonly IUsuarioService _usuarioService;

        public UsuariosController()
            : this(new UsuarioService())
        {
        }

        public UsuariosController(IUsuarioService usuarioService)
        {
            _usuarioService = usuarioService ?? throw new ArgumentNullException(nameof(usuarioService));
        }

        [HttpGet]
        [Route("")]
        public async Task<IHttpActionResult> GetAll()
        {
            var list = await _usuarioService.GetAllAsync().ConfigureAwait(false);
            return Ok(list);
        }

        [HttpGet]
        [Route("{id:int}")]
        public async Task<IHttpActionResult> GetByID(int id)
        {
            var list = await _usuarioService.GetByIdAsync(id).ConfigureAwait(false);
            return Ok(list);
        }

        [HttpGet]
        [Route("roles")]
        public async Task<IHttpActionResult> GetRoles()
        {
            var roles = await _usuarioService.GetRolesAsync().ConfigureAwait(false);
            return Ok(roles);
        }

        [HttpPost]
        [Route("")]
        public async Task<IHttpActionResult> Create([FromBody] UsuarioDto dto)
        {
            await _usuarioService.CreateAsync(dto).ConfigureAwait(false);
            return Ok("Usuario creado.");
        }

        [HttpPut]
        [Route("")]
        public async Task<IHttpActionResult> Update([FromBody] UsuarioUpdateDto dto)
        {
            await _usuarioService.UpdateAsync(dto).ConfigureAwait(false);
            return Ok("Usuario actualizado.");
        }

        [HttpDelete]
        [Route("{id:int}")]
        public async Task<IHttpActionResult> Delete(int id)
        {
            await _usuarioService.DeleteAsync(id).ConfigureAwait(false);
            return Ok("Usuario eliminado.");
        }
    }
}
