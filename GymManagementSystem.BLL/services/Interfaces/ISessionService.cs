using GymManagementSystem.BLL.Helpers;
using GymManagementSystem.BLL.ViewModels.SessionViewModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CreateSessionViewModel = GymManagementSystem.BLL.ViewModels.SessionViewModels.CreateSessionViewModel;

namespace GymManagementSystem.BLL.services.Interfaces
{
    public interface ISessionService
    {
        Task<IEnumerable<SessionViewModel>> GetAllSessionAsync(CancellationToken ct= default);
        Task<Result> CreateSessionAsync(CreateSessionViewModel model , CancellationToken ct=default );
        Task<IEnumerable<CategorySelectViewModel>> GetCategooriesForDropDownAsync (CancellationToken ct=default);
        Task<IEnumerable<TrainerSelectViewModel>> GetTrainersForDropDownAsync(CancellationToken ct = default);
        Task<SessionViewModel?> GetSessionByIdAsync(int id, CancellationToken ct = default);
        Task<UpdateSessionViewModel?> GetSessionToUpdateAsync(int sessionId, CancellationToken ct = default);
        Task<Result> UpdateSessionAsync(int sessionId, UpdateSessionViewModel model, CancellationToken ct = default);
        Task<Result> RemoveSessionAsync(int sessionId, CancellationToken ct = default);
    }

}
