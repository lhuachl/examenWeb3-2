using examenWeb3_2.Application.Ports;
using examenWeb3_2.models;
using examenWeb3_2.models.Enums;

namespace examenWeb3_2.Infrastructure.Adapters
{
    public class MiembroInMemoryRepository : IMiembroRepository
    {
        private readonly List<Miembro> _miembros = new();
        private int _nextId = 1;

        public MiembroInMemoryRepository()
        {
            // Datos iniciales de ejemplo
            _miembros.Add(new Miembro { Id = _nextId++, Nombre = "Juan", Apellidos = "Pérez", Rol = RolMiembro.Developer });
            _miembros.Add(new Miembro { Id = _nextId++, Nombre = "María", Apellidos = "García", Rol = RolMiembro.Tester });
            _miembros.Add(new Miembro { Id = _nextId++, Nombre = "Carlos", Apellidos = "López", Rol = RolMiembro.Lider });
        }

        public Task<IEnumerable<Miembro>> GetAllAsync()
        {
            return Task.FromResult<IEnumerable<Miembro>>(_miembros.ToList());
        }

        public Task<Miembro?> GetByIdAsync(int id)
        {
            var miembro = _miembros.FirstOrDefault(m => m.Id == id);
            return Task.FromResult(miembro);
        }

        public Task<Miembro> CreateAsync(Miembro miembro)
        {
            miembro.Id = _nextId++;
            _miembros.Add(miembro);
            return Task.FromResult(miembro);
        }

        public Task<Miembro?> UpdateAsync(int id, Miembro miembro)
        {
            var existingMiembro = _miembros.FirstOrDefault(m => m.Id == id);
            if (existingMiembro == null)
            {
                return Task.FromResult<Miembro?>(null);
            }

            existingMiembro.Nombre = miembro.Nombre;
            existingMiembro.Apellidos = miembro.Apellidos;
            existingMiembro.Rol = miembro.Rol;

            return Task.FromResult<Miembro?>(existingMiembro);
        }

        public Task<bool> DeleteAsync(int id)
        {
            var miembro = _miembros.FirstOrDefault(m => m.Id == id);
            if (miembro == null)
            {
                return Task.FromResult(false);
            }

            _miembros.Remove(miembro);
            return Task.FromResult(true);
        }
    }
}
