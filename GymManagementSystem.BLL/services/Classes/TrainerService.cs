using GymManagementSystem.BLL.services.Interfaces;
using GymManagementSystem.BLL.ViewModels.MemberViewModels;
using GymManagementSystem.BLL.ViewModels.TranierViewModels;
using GymManagementSystem.DAL.Data.Models;
using GymManagementSystem.DAL.Repositories.Interfaces;

public class TrainerService : ITrainerService
{
    private readonly IUnitOfWork _unitOfWork;

    public IUnitOfWork UnitOfWork { get; }

    public TrainerService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<IEnumerable<TrainerViewModel>> GetAllMembersAsync(CancellationToken ct = default)
    {
        var trainers = await _unitOfWork.GetRepository<Trainer>().GetALLAsync(ct: ct);

        if (!trainers.Any())
            return [];
        var trainerViewModels = trainers.Select(t => new TrainerViewModel
        {
            Id = t.Id,
            Name = t.Name,
            Email = t.Email,
            Phone = t.Phone,
            Gender = t.Gender,
            DateOfBirth = t.DateOfBirth.ToShortDateString(),
            Address = $"{t.Address.BuildingNumber}, {t.Address.Street}, {t.Address.City}",
            Specialites = t.Specialites,
        });
        return trainerViewModels;

    }
    public async Task<TrainerViewModel?> GetTranierDetailsAsync(int tranierId, CancellationToken ct = default)
    {
        var member = await _unitOfWork.GetRepository<Trainer>().GetByIdAsync(tranierId, ct);
        return member == null ? null : new TrainerViewModel
        {
            Id = member.Id,
            Name = member.Name,
            Email = member.Email,
            Phone = member.Phone,
            Gender = member.Gender,
            Address = $"{member.Address.BuildingNumber}, {member.Address.Street}, {member.Address.City}",
            DateOfBirth = member.DateOfBirth.ToShortDateString(),
            Specialites = member.Specialites
        };
    }
    public async Task<bool> CreateTrainerAsync(CreateTrainerViewModel Tranier, CancellationToken ct = default)
    {
        if (await _unitOfWork.GetRepository<Trainer>().AnyAsync(m => m.Email == Tranier.Email, ct))
            return false;
        if (await _unitOfWork.GetRepository<Trainer>().AnyAsync(m => m.Phone == Tranier.Phone, ct))
            return false;

        var trainer = new Trainer
        {
            Name = Tranier.Name,
            Email = Tranier.Email,
            Phone = Tranier.Phone,
            Address = new Address
            {
                BuildingNumber = Tranier.BuildingNumber,
                City = Tranier.City,
                Street = Tranier.Street
            },
            DateOfBirth = Tranier.DateOfBirth,
            Gender = Tranier.Gender,
            Specialites = Tranier.Specialites,
        };
        _unitOfWork.GetRepository<Trainer>().AddAsync(trainer);
        var result = await _unitOfWork.SaveChangesAsync(ct);
        return result > 0;
    }
    public async Task<TrainerToUpdateViewModel?> GetTrainerToUpdateAsync(int trainerId, CancellationToken ct = default)
    {
        var trainer = await _unitOfWork.GetRepository<Trainer>().GetByIdAsync(trainerId, ct);
        if (trainer == null)
            return null;
        return new TrainerToUpdateViewModel
        {
            Name = trainer.Name,
            Email = trainer.Email,
            Phone = trainer.Phone,
            BuildingNumber = trainer.Address.BuildingNumber,
            City = trainer.Address.City,
            Street = trainer.Address.Street,
            Specialites = trainer.Specialites
        };
    }
    public async Task<bool> RemoveTrainerAsync(int trainerId, CancellationToken ct = default)
    {
        var trainer = await _unitOfWork.GetRepository<Trainer>().GetByIdAsync(trainerId, ct);
        if (trainer == null)
            return false;
        var futureSessions = await _unitOfWork.GetRepository<Session>().AnyAsync(S => S.TrainerId == trainerId && S.StartDate > DateTime.Now, ct);
        if (futureSessions)
            return false;
        _unitOfWork.GetRepository<Trainer>().DeleteAsync(trainer,ct);
        var result = await _unitOfWork.SaveChangesAsync(ct);
        return result > 0;
    }
    public async Task<bool> UpdateTrainerDetailsAsync(int trainerId, TrainerToUpdateViewModel tranier, CancellationToken ct = default)
    {
        var trainer = await _unitOfWork.GetRepository<Trainer>().GetByIdAsync(trainerId, ct);
        if (trainer == null)
            return false;

        if (await _unitOfWork.GetRepository<Trainer>().AnyAsync(m => m.Email == tranier.Email && m.Id != trainerId, ct))
            return false;
        if (await _unitOfWork.GetRepository<Trainer>().AnyAsync(m => m.Phone == tranier.Phone && m.Id != trainerId, ct))
            return false;

        trainer.Name = tranier.Name;
        trainer.Email = tranier.Email;
        trainer.Phone = tranier.Phone;
        trainer.Address.BuildingNumber = tranier.BuildingNumber;
        trainer.Address.City = tranier.City;
        trainer.Address.Street = tranier.Street;
        trainer.UpdatedAt = DateTime.Now;
        trainer.Specialites = (string)tranier.Specialites;
        _unitOfWork.GetRepository<Trainer>().UpdateAsync(trainer, ct);
        var result = await _unitOfWork.SaveChangesAsync(ct);
        return result > 0;

    }

    public Task<bool> CreateTrainerAsync(GymManagementSystem.PL.Controllers.CreateTrainerViewModel model, CancellationToken ct)
    {
        throw new NotImplementedException();
    }

    public Task<string?> GetAllTrainersAsync(CancellationToken ct)
    {
        throw new NotImplementedException();
    }

    public Task<bool> GetTrainerAsync(int id, CancellationToken ct)
    {
        throw new NotImplementedException();
    }

    Task<string?> ITrainerService.GetTrainerToUpdateAsync(int id, CancellationToken ct)
    {
        throw new NotImplementedException();
    }
}

public interface ITrainerService
{
    Task<bool> CreateTrainerAsync(GymManagementSystem.PL.Controllers.CreateTrainerViewModel model, CancellationToken ct);
    Task<string?> GetAllTrainersAsync(CancellationToken ct);
    Task<bool> GetTrainerAsync(int id, CancellationToken ct);
    Task<string?> GetTrainerToUpdateAsync(int id, CancellationToken ct);
    Task<bool> UpdateTrainerDetailsAsync(int id, TrainerToUpdateViewModel model, CancellationToken ct);
}

