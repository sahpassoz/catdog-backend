using catdog_backend_api.Extensions;
using catdog_backend_domain.Dtos;
using catdog_backend_domain.services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace catdog_backend_api.Controllers
{
    [ApiController]
    [Authorize]
    [Route("api/eventos")]
    public class EventoController : ControllerBase
    {
        private readonly IEventoService _eventoService;

        public EventoController(IEventoService eventoService)
        {
            _eventoService = eventoService;
        }

        [HttpGet]
        [ProducesResponseType(typeof(List<EventoDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
        public async Task<ActionResult<List<EventoDto>>> Get([FromQuery] EventoQueryParams query, CancellationToken ct)
        {
            var eventos = await _eventoService.ListarAsync(
                User.GetUserId(),
                User.GetPerfil(),
                User.GetEntidadeId(),
                query,
                ct);
            return Ok(eventos);
        }

        [HttpGet("{id:int}")]
        [ProducesResponseType(typeof(EventoDto), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status403Forbidden)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
        public async Task<ActionResult<EventoDto>> GetById(int id, CancellationToken ct)
        {
            var evento = await _eventoService.ObterPorIdAsync(
                id,
                User.GetUserId(),
                User.GetPerfil(),
                User.GetEntidadeId(),
                ct);
            return Ok(evento);
        }

        [HttpPost]
        [ProducesResponseType(typeof(EventoDto), StatusCodes.Status201Created)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status403Forbidden)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
        public async Task<ActionResult<EventoDto>> Post([FromBody] EventoCreateDto dto, CancellationToken ct)
        {
            var created = await _eventoService.CriarAsync(
                dto,
                User.GetUserId(),
                User.GetPerfil(),
                User.GetEntidadeId(),
                ct);
            return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
        }

        [HttpDelete("{id:int}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status403Forbidden)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Delete(int id, CancellationToken ct)
        {
            await _eventoService.RemoverAsync(
                id,
                User.GetUserId(),
                User.GetPerfil(),
                User.GetEntidadeId(),
                ct);
            return NoContent();
        }
    }
}
