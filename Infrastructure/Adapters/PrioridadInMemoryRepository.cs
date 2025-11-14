using examenWeb3_2.Application.Ports;
using examenWeb3_2.models;
using examenWeb3_2.models.Enums;

namespace examenWeb3_2.Infrastructure.Adapters
{
    public class PrioridadInMemoryRepository : IPrioridadRepository
    {
        private readonly List<Prioridad> _prioridades = new();
        private int _nextId = 1;

        public PrioridadInMemoryRepository()
        {
            // Datos iniciales de ejemplo
            _prioridades.Add(new Prioridad { Id = _nextId++, Nombre = NivelPrioridad.Baja });
            _prioridades.Add(new Prioridad { Id = _nextId++, Nombre = NivelPrioridad.Media });
            _prioridades.Add(new Prioridad { Id = _nextId++, Nombre = NivelPrioridad.Alta });
        }

        public Task<IEnumerable<Prioridad>> GetAllAsync()
        {
            return Task.FromResult<IEnumerable<Prioridad>>(_prioridades.ToList());
        }

        public Task<Prioridad?> GetByIdAsync(int id)
        {
            var prioridad = _prioridades.FirstOrDefault(p => p.Id == id);
            return Task.FromResult(prioridad);
        }

        public Task<Prioridad> CreateAsync(Prioridad prioridad)
        {
            prioridad.Id = _nextId++;
            _prioridades.Add(prioridad);
            return Task.FromResult(prioridad);
        }

        public Task<Prioridad?> UpdateAsync(int id, Prioridad prioridad)
        {
            var existingPrioridad = _prioridades.FirstOrDefault(p => p.Id == id);
            if (existingPrioridad == null)
            {
                return Task.FromResult<Prioridad?>(null);
            }

            existingPrioridad.Nombre = prioridad.Nombre;

            return Task.FromResult<Prioridad?>(existingPrioridad);
        }

        public Task<bool> DeleteAsync(int id)
        {
            var prioridad = _prioridades.FirstOrDefault(p => p.Id == id);
            if (prioridad == null)
            {
                return Task.FromResult(false);
            }

            _prioridades.Remove(prioridad);
            return Task.FromResult(true);
        }
    }
}
