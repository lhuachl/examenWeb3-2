using examenWeb3_2.models;

namespace examenWeb3_2.Application.Ports
{
    public interface IMiembroRepository
    {
        Task<IEnumerable<Miembro>> GetAllAsync();
        Task<Miembro?> GetByIdAsync(int id);
        Task<Miembro> CreateAsync(Miembro miembro);
        Task<Miembro?> UpdateAsync(int id, Miembro miembro);
        Task<bool> DeleteAsync(int id);
    }
}
