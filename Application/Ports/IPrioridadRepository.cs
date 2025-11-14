using examenWeb3_2.models;

namespace examenWeb3_2.Application.Ports
{
    public interface IPrioridadRepository
    {
        Task<IEnumerable<Prioridad>> GetAllAsync();
        Task<Prioridad?> GetByIdAsync(int id);
        Task<Prioridad> CreateAsync(Prioridad prioridad);
        Task<Prioridad?> UpdateAsync(int id, Prioridad prioridad);
        Task<bool> DeleteAsync(int id);
    }
}
