using GymManagementSystem.DAL.Repositories.Classes;

namespace GymManagementSystem.PL.Controllers
{
    public interface IPlanRepository 
    {
        Task<string?> GetALLAsync(CancellationToken ct);
        Task<string?> GetByIdAsync(int id, CancellationToken ct);
    }
}