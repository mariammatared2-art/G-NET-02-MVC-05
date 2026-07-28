using AutoMapper;
using DocumentFormat.OpenXml.Office2010.Excel;
using GymManagementSystem.BLL.Helpers;
using GymManagementSystem.BLL.services.Interfaces;
using GymManagementSystem.BLL.ViewModels.SessionViewModels;
using GymManagementSystem.DAL.Data.Models;
using GymManagementSystem.DAL.Data.Models.Enums;
using GymManagementSystem.DAL.Repositories.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CreateSessionViewModel = GymManagementSystem.BLL.ViewModels.SessionViewModels.CreateSessionViewModel;

namespace GymManagementSystem.BLL.services.Classes
{
    public class SessionService : ISessionService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public SessionService(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }



        public async Task<IEnumerable<SessionViewModel>> GetAllSessionAsync(CancellationToken ct)
        {
            var sessions = await _unitOfWork.SessionRepository.GetAllSessionsWithTrainerAndCategoryAsync(ct);
            if (!sessions.Any())
                return [];
            sessions.OrderByDescending(S => S.StartDate);
            var sessionViewModel = _mapper.Map<IEnumerable<SessionViewModel>>(sessions);
            foreach (var session in sessionViewModel)
            {
                session.AvailableSlots = session.Capacity - await _unitOfWork.SessionRepository.GetCountOfBookedSlotsAsync(session.Id, ct);
            }
            return sessionViewModel;



        }
        public async Task<Result> CreateSessionAsync(CreateSessionViewModel model, CancellationToken ct = default)
        {
            if (model.EndDate <= model.StartDate)
                return Result.Validation("End date must be After start date");
            if (model.StartDate <= DateTime.Now)
                return Result.Validation("Start date must be After current date");
            var trainerRepo = _unitOfWork.GetRepository<Trainer>();
            var trainer = await trainerRepo.GetByIdAsync(model.TrainerId, ct);
            if (trainer == null)
                return Result.NotFound("Trainer not found");
            if (await _unitOfWork.SessionRepository.AnyAsync(S => S.TrainerId == model.TrainerId && (S.StartDate <= model.StartDate && S.EndDate >= model.StartDate) || (model.StartDate <= S.StartDate && model.EndDate >= S.StartDate), ct))
                return Result.Validation("Trainer is already booked for this time");
            var categoryRepo = _unitOfWork.GetRepository<Category>();
            var category = await categoryRepo.GetByIdAsync(model.CategoryId, ct);
            if (category == null) return Result.NotFound("Category not found");

            var IsValiedSpeciality = Enum.TryParse<Specialties>(category.CategoryName, true, out var Categoryspeciality);
            if (!IsValiedSpeciality || trainer.Specialties != Categoryspeciality)
                return Result.Validation("Trainer's specialty does not match category");
            var session = _mapper.Map<Session>(model);
            _unitOfWork.SessionRepository.AddAsync(session);
            var result = await _unitOfWork.SaveChangesAsync();
            return result > 0 ? Result.Ok() : Result.Fail("Failed to create session", ResultKind.Conflict);
        }

        public async Task<IEnumerable<CategorySelectViewModel>> GetCategooriesForDropDownAsync(CancellationToken ct = default)
        {
            var Categories = await _unitOfWork.GetRepository<Category>().GetALLAsync(ct: ct);
            return _mapper.Map<IEnumerable<CategorySelectViewModel>>(Categories);
        }

        public async Task<IEnumerable<TrainerSelectViewModel>> GetTrainersForDropDownAsync(CancellationToken ct = default)
        {
            var trainers = await _unitOfWork.GetRepository<Trainer>().GetALLAsync(ct: ct);
            return _mapper.Map<IEnumerable<TrainerSelectViewModel>>(trainers);

        }

        public async Task<SessionViewModel?> GetSessionByIdAsync(int sessionId, CancellationToken ct = default)
        {
            var session = await _unitOfWork.SessionRepository.GetAllSessionsWithTrainerAndCategoryAsync(sessionId, ct);
            if (session == null)
                return null;
            var sessionViewModel = _mapper.Map<SessionViewModel>(session);
            sessionViewModel.AvailableSlots = sessionViewModel.Capacity - await _unitOfWork.SessionRepository.GetCountOfBookedSlotsAsync(sessionId, ct);
            return sessionViewModel;
        }

        public async Task<UpdateSessionViewModel?> GetSessionToUpdateAsync(int sessionId, CancellationToken ct = default)
        {
            var session = await _unitOfWork.SessionRepository.GetByIdAsync(sessionId, ct);
            if (session == null)
                return null;

            if (!await IsvalidSessionForUpdateAsync(session, ct))
                return null;
            return _mapper.Map<UpdateSessionViewModel>(session);
        } 
        public async Task<Result> UpdateSessionAsync(int sessionId, UpdateSessionViewModel model, CancellationToken ct = default)
        {
            var session = await _unitOfWork.SessionRepository.GetByIdAsync(sessionId, ct);
            if (session == null)
                return Result.NotFound("Session not found");
            if(session.StartDate<=DateTime.Now)
                return Result.Fail("Cannot update session that has already started");
            var bookingsCount = await _unitOfWork.SessionRepository.GetCountOfBookedSlotsAsync(session.Id, ct);
            if(bookingsCount > 0)
                return Result.Fail("Cannot update session that has bookings");
            if(model.EndDate<=model.StartDate)
                return Result.Validation("End date must be after start date");
            if(model.StartDate<=DateTime.Now)
                return Result.Validation("Start date must be in the future");
            var trainerRepo = _unitOfWork.GetRepository<Trainer>();
            var trainer = await trainerRepo.GetByIdAsync(model.TrainerId, ct);
            if (trainer == null)
                return Result.NotFound("Trainer not found");
            var isUnAvailable = await _unitOfWork.SessionRepository.AnyAsync(S => S.TrainerId == model.TrainerId && S.Id != session.Id && ((S.StartDate <= model.StartDate && S.EndDate >= model.StartDate) || (model.StartDate <= S.StartDate && model.EndDate >= S.StartDate)), ct);
            if (isUnAvailable)
                return Result.Fail("Trainer is already booked for this time");
            var categoryRepo = _unitOfWork.GetRepository<Category>();
            var category = await categoryRepo.GetByIdAsync(session.CategoryId, ct);
            var IsValiedSpeciality = Enum.TryParse<Specialties>(category.CategoryName, true, out var Categoryspeciality);
            if (!IsValiedSpeciality || trainer.Specialties != Categoryspeciality)
                return Result.Validation("Trainer's specialty does not match category");
            _mapper.Map(model, session);
            session.UpdatedAt = DateTime.Now;
            _unitOfWork.SessionRepository.UpdateAsync(session);
            var result = await _unitOfWork.SaveChangesAsync(ct);
            return result > 0 ? Result.Ok() : Result.Fail("Failed to update session", ResultKind.Conflict);
        }
        public async Task<Result> RemoveSessionAsync(int sessionId, CancellationToken ct = default)
        {
           var session = await _unitOfWork.SessionRepository.GetByIdAsync(sessionId, ct);
            if (session == null)
                return Result.NotFound("Session not found" );
            if (session.StartDate <= DateTime.Now)
                return Result.Fail("Cannot remove session that has already started");
            var bookingsCount = await _unitOfWork.SessionRepository.GetCountOfBookedSlotsAsync(sessionId, ct);
            if (bookingsCount > 0)
                return Result.Fail("Cannot remove session that has bookings");
            _unitOfWork.SessionRepository.DeleteAsync(session);
            var result = await _unitOfWork.SaveChangesAsync(ct);
            return result > 0 ? Result.Ok() : Result.Fail("Failed to remove session", ResultKind.Conflict);
        }

        private async Task<bool> IsvalidSessionForUpdateAsync(Session session, CancellationToken ct = default)
        {
            if (session.StartDate <= DateTime.Now)
                return false;
            var bookingsCount = await _unitOfWork.SessionRepository.GetCountOfBookedSlotsAsync(session.Id, ct);
            return bookingsCount == 0;
        }

        
    }
}
