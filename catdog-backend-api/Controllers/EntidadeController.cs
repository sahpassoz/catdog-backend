using catdog_backend_domain.Dtos;
using catdog_backend_domain.services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace catdog_backend_api.Controllers
{
    [ApiController]
    [Route("api/entidades")]
    public class EntidadeController : ControllerBase
    {
        private readonly IEntidadeService _entidadeService;

        public EntidadeController(IEntidadeService entidadeService)
        {
            _entidadeService = entidadeService;
        }

        [HttpGet]
        [AllowAnonymous]
        [ProducesResponseType(typeof(List<EntidadeDto>), StatusCodes.Status200OK)]
        public async Task<ActionResult<List<EntidadeDto>>> Get(CancellationToken ct)
        {
            var entidades = await _entidadeService.ListarAsync(ct);
            return Ok(entidades);
        }

        [HttpGet("{id:int}")]
        [AllowAnonymous]
        [ProducesResponseType(typeof(EntidadeDto), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
        public async Task<ActionResult<EntidadeDto>> GetById(int id, CancellationToken ct)
        {
            var entidade = await _entidadeService.ObterPorIdAsync(id, ct);
            return Ok(entidade);
        }

        [HttpPost]
        [Authorize]
        [ProducesResponseType(typeof(EntidadeDto), StatusCodes.Status201Created)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
        public async Task<ActionResult<EntidadeDto>> Post([FromBody] EntidadeCreateDto dto, CancellationToken ct)
        {
            var created = await _entidadeService.CriarAsync(dto, ct);
            return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
        }
    }
}
