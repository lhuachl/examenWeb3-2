using Microsoft.AspNetCore.Mvc;
using examenWeb3_2.Application.Ports;
using examenWeb3_2.models;

namespace examenWeb3_2.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PrioridadController : ControllerBase
    {
        private readonly IPrioridadRepository _repository;

        public PrioridadController(IPrioridadRepository repository)
        {
            _repository = repository;
        }

        // GET: api/Prioridad
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Prioridad>>> GetAll()
        {
            var prioridades = await _repository.GetAllAsync();
            return Ok(prioridades);
        }

        // GET api/Prioridad/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Prioridad>> GetById(int id)
        {
            var prioridad = await _repository.GetByIdAsync(id);
            if (prioridad == null)
            {
                return NotFound($"Prioridad con Id {id} no encontrada");
            }
            return Ok(prioridad);
        }

        // POST api/Prioridad
        [HttpPost]
        public async Task<ActionResult<Prioridad>> Create([FromBody] Prioridad prioridad)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var createdPrioridad = await _repository.CreateAsync(prioridad);
            return CreatedAtAction(nameof(GetById), new { id = createdPrioridad.Id }, createdPrioridad);
        }

        // PUT api/Prioridad/5
        [HttpPut("{id}")]
        public async Task<ActionResult<Prioridad>> Update(int id, [FromBody] Prioridad prioridad)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var updatedPrioridad = await _repository.UpdateAsync(id, prioridad);
            if (updatedPrioridad == null)
            {
                return NotFound($"Prioridad con Id {id} no encontrada");
            }

            return Ok(updatedPrioridad);
        }

        // DELETE api/Prioridad/5
        [HttpDelete("{id}")]
        public async Task<ActionResult> Delete(int id)
        {
            var deleted = await _repository.DeleteAsync(id);
            if (!deleted)
            {
                return NotFound($"Prioridad con Id {id} no encontrada");
            }

            return NoContent();
        }
    }
}
