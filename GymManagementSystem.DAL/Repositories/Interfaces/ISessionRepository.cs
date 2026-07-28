using GymManagementSystem.DAL.Data.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymManagementSystem.DAL.Repositories.Interfaces
{
    public interface ISessionRepository : IGenericRepository<Session> 
    {
        void DeleteAsync(Session session);
        Task<IEnumerable<Session>> GetAllSessionsWithTrainerAndCategoryAsync(int sessionId, CancellationToken ct=default);
        Task<int>GetCountOfBookedSlotsAsync(int sessionId, CancellationToken ct=default);
        Task<Session?> GetSessionWithTrainerAndCategoryAsync(int sessionId, CancellationToken ct=default);
        void UpdateAsync(Session session);
    }
}
