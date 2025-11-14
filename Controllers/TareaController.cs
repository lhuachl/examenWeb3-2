using Microsoft.AspNetCore.Mvc;
using examenWeb3_2.Application.Ports;
using examenWeb3_2.models;

namespace examenWeb3_2.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TareaController : ControllerBase
    {
        private readonly ITareaRepository _repository;

        public TareaController(ITareaRepository repository)
        {
            _repository = repository;
        }

        // GET: api/Tarea
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Tarea>>> GetAll()
        {
            var tareas = await _repository.GetAllAsync();
            return Ok(tareas);
        }

        // GET api/Tarea/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Tarea>> GetById(int id)
        {
            var tarea = await _repository.GetByIdAsync(id);
            if (tarea == null)
            {
                return NotFound($"Tarea con Id {id} no encontrada");
            }
            return Ok(tarea);
        }

        // POST api/Tarea
        [HttpPost]
        public async Task<ActionResult<Tarea>> Create([FromBody] Tarea tarea)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var createdTarea = await _repository.CreateAsync(tarea);
            return CreatedAtAction(nameof(GetById), new { id = createdTarea.Id }, createdTarea);
        }

        // PUT api/Tarea/5
        [HttpPut("{id}")]
        public async Task<ActionResult<Tarea>> Update(int id, [FromBody] Tarea tarea)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var updatedTarea = await _repository.UpdateAsync(id, tarea);
            if (updatedTarea == null)
            {
                return NotFound($"Tarea con Id {id} no encontrada");
            }

            return Ok(updatedTarea);
        }

        // DELETE api/Tarea/5
        [HttpDelete("{id}")]
        public async Task<ActionResult> Delete(int id)
        {
            var deleted = await _repository.DeleteAsync(id);
            if (!deleted)
            {
                return NotFound($"Tarea con Id {id} no encontrada");
            }

            return NoContent();
        }
    }
}
