using catdog_backend_api.Extensions;
using catdog_backend_domain.Dtos;
using catdog_backend_domain.services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace catdog_backend_api.Controllers
{
    [ApiController]
    [Authorize]
    [Route("api/animais")]
    public class AnimalController : ControllerBase
    {
        private readonly IAnimalService _animalService;

        public AnimalController(IAnimalService animalService)
        {
            _animalService = animalService;
        }

        [HttpGet]
        [ProducesResponseType(typeof(List<AnimalDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
        public async Task<ActionResult<List<AnimalDto>>> Get([FromQuery] string? busca, CancellationToken ct)
        {
            var animais = await _animalService.ListarAsync(User.GetUserId(), User.GetPerfil(), busca, ct);
            return Ok(animais);
        }

        [HttpGet("{id:int}")]
        [ProducesResponseType(typeof(AnimalDto), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status403Forbidden)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
        public async Task<ActionResult<AnimalDto>> GetById(int id, CancellationToken ct)
        {
            var animal = await _animalService.ObterPorIdAsync(id, User.GetUserId(), User.GetPerfil(), ct);
            return Ok(animal);
        }

        [HttpPost]
        [ProducesResponseType(typeof(AnimalDto), StatusCodes.Status201Created)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
        public async Task<ActionResult<AnimalDto>> Post([FromBody] AnimalCreateDto dto, CancellationToken ct)
        {
            var created = await _animalService.CriarAsync(dto, User.GetUserId(), ct);
            return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
        }

        [HttpPut("{id:int}")]
        [ProducesResponseType(typeof(AnimalDto), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status403Forbidden)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
        public async Task<ActionResult<AnimalDto>> Put(int id, [FromBody] AnimalUpdateDto dto, CancellationToken ct)
        {
            var updated = await _animalService.AtualizarAsync(id, dto, User.GetUserId(), ct);
            return Ok(updated);
        }

        [HttpDelete("{id:int}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status403Forbidden)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Delete(int id, CancellationToken ct)
        {
            await _animalService.RemoverAsync(id, User.GetUserId(), ct);
            return NoContent();
        }
    }
}
