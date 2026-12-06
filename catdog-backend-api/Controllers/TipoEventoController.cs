using catdog_backend_domain.Dtos;
using catdog_backend_domain.services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace catdog_backend_api.Controllers
{
    [ApiController]
    [Route("api/tipos-evento")]
    public class TipoEventoController : ControllerBase
    {
        private readonly ITipoEventoService _tipoEventoService;

        public TipoEventoController(ITipoEventoService tipoEventoService)
        {
            _tipoEventoService = tipoEventoService;
        }

        [HttpGet]
        [AllowAnonymous]
        [ProducesResponseType(typeof(List<TipoEventoDto>), StatusCodes.Status200OK)]
        public async Task<ActionResult<List<TipoEventoDto>>> Get(CancellationToken ct)
        {
            var tipos = await _tipoEventoService.ListarAsync(ct);
            return Ok(tipos);
        }
    }
}
