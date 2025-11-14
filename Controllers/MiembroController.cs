using Microsoft.AspNetCore.Mvc;
using examenWeb3_2.Application.Ports;
using examenWeb3_2.models;

namespace examenWeb3_2.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MiembroController : ControllerBase
    {
        private readonly IMiembroRepository _repository;

        public MiembroController(IMiembroRepository repository)
        {
            _repository = repository;
        }

        // GET: api/Miembro
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Miembro>>> GetAll()
        {
            var miembros = await _repository.GetAllAsync();
            return Ok(miembros);
        }

        // GET api/Miembro/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Miembro>> GetById(int id)
        {
            var miembro = await _repository.GetByIdAsync(id);
            if (miembro == null)
            {
                return NotFound($"Miembro con Id {id} no encontrado");
            }
            return Ok(miembro);
        }

        // POST api/Miembro
        [HttpPost]
        public async Task<ActionResult<Miembro>> Create([FromBody] Miembro miembro)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var createdMiembro = await _repository.CreateAsync(miembro);
            return CreatedAtAction(nameof(GetById), new { id = createdMiembro.Id }, createdMiembro);
        }

        // PUT api/Miembro/5
        [HttpPut("{id}")]
        public async Task<ActionResult<Miembro>> Update(int id, [FromBody] Miembro miembro)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var updatedMiembro = await _repository.UpdateAsync(id, miembro);
            if (updatedMiembro == null)
            {
                return NotFound($"Miembro con Id {id} no encontrado");
            }

            return Ok(updatedMiembro);
        }

        // DELETE api/Miembro/5
        [HttpDelete("{id}")]
        public async Task<ActionResult> Delete(int id)
        {
            var deleted = await _repository.DeleteAsync(id);
            if (!deleted)
            {
                return NotFound($"Miembro con Id {id} no encontrado");
            }

            return NoContent();
        }
    }
}
