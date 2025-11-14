using examenWeb3_2.Application.Ports;
using examenWeb3_2.models;
using examenWeb3_2.models.Enums;

namespace examenWeb3_2.Infrastructure.Adapters
{
    public class TareaInMemoryRepository : ITareaRepository
    {
        private readonly List<Tarea> _tareas = new();
        private int _nextId = 1;

        public TareaInMemoryRepository()
        {
            // Datos iniciales de ejemplo
            _tareas.Add(new Tarea 
            { 
                Id = _nextId++, 
                Titulo = "Implementar API", 
                Descripcion = "Crear endpoints REST para la aplicación",
                FechaCreacion = DateTime.Now.AddDays(-5),
                Estado = EstadoTarea.InProgress
            });
            _tareas.Add(new Tarea 
            { 
                Id = _nextId++, 
                Titulo = "Pruebas unitarias", 
                Descripcion = "Desarrollar tests para los controladores",
                FechaCreacion = DateTime.Now.AddDays(-3),
                Estado = EstadoTarea.Todo
            });
            _tareas.Add(new Tarea 
            { 
                Id = _nextId++, 
                Titulo = "Documentación", 
                Descripcion = "Documentar la API con Swagger",
                FechaCreacion = DateTime.Now.AddDays(-1),
                Estado = EstadoTarea.Done
            });
        }

        public Task<IEnumerable<Tarea>> GetAllAsync()
        {
            return Task.FromResult<IEnumerable<Tarea>>(_tareas.ToList());
        }

        public Task<Tarea?> GetByIdAsync(int id)
        {
            var tarea = _tareas.FirstOrDefault(t => t.Id == id);
            return Task.FromResult(tarea);
        }

        public Task<Tarea> CreateAsync(Tarea tarea)
        {
            tarea.Id = _nextId++;
            tarea.FechaCreacion = DateTime.Now;
            _tareas.Add(tarea);
            return Task.FromResult(tarea);
        }

        public Task<Tarea?> UpdateAsync(int id, Tarea tarea)
        {
            var existingTarea = _tareas.FirstOrDefault(t => t.Id == id);
            if (existingTarea == null)
            {
                return Task.FromResult<Tarea?>(null);
            }

            existingTarea.Titulo = tarea.Titulo;
            existingTarea.Descripcion = tarea.Descripcion;
            existingTarea.Estado = tarea.Estado;

            return Task.FromResult<Tarea?>(existingTarea);
        }

        public Task<bool> DeleteAsync(int id)
        {
            var tarea = _tareas.FirstOrDefault(t => t.Id == id);
            if (tarea == null)
            {
                return Task.FromResult(false);
            }

            _tareas.Remove(tarea);
            return Task.FromResult(true);
        }
    }
}
