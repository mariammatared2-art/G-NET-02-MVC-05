using AutoMapper;
using GymManagementSystem.BLL.services.Interfaces;
using GymManagementSystem.BLL.ViewModels.MemberViewModels;
using GymManagementSystem.DAL.Data.Models;
using GymManagementSystem.DAL.Repositories.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymManagementSystem.BLL.services.Classes
{
    public class MemberService : IMemberService
    {
        private readonly IGenericRepository<Member> _memberRepo;
        private readonly IGenericRepository<Membership> _membershipRepo;
        private readonly IGenericRepository<Plan> _planRepo;
        private readonly IGenericRepository<HealthRecord> _healthRecordRepo;
        private readonly IGenericRepository<Booking> _bookingRepo;
        private readonly IUnitOfWork unitOfWork;
        private IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public MemberService(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<bool> CreateMemberAsync(CreateMemberViewModel model, CancellationToken ct = default)
        { 
            var repo = _unitOfWork.GetRepository<Member>();
            var EmailExists = await repo.AnyAsync(m => m.Email == model.Email, ct);
            var PhoneExists = await repo.AnyAsync(m => m.Phone == model.Phone, ct);
            if (EmailExists || PhoneExists)
                return false;
            var member = _mapper.Map<CreateMemberViewModel, Member>(model);
            //    new Member
            //{
            //    Name = model.Name,
            //    Email = model.Email,
            //    Phone = model.Phone,
            //    Address = new Address
            //    {
            //        BuildingNumber = model.BuildingNumber,
            //        City = model.City,
            //        Street = model.Street
            //    },
            //    DateOfBirth = model.DateOfBirth,
            //    Gender = model.Gender,
            //    HealthRecord = new HealthRecord
            //    {
            //        Height = model.HealthRecordViewModel.Height,
            //        Weight = model.HealthRecordViewModel.Weight,
            //        BloodType = model.HealthRecordViewModel.BloodType,
            //        Note = model.HealthRecordViewModel.Note



            //    }

            };
           repo.AddAsync(member);
            var result = await _unitOfWork.SaveChangesAsync(ct);
            return result > 0;
        }

        public Task<bool> CreateMemberAsync()
        {
            throw new NotImplementedException();
        }

        public async Task<IEnumerable<MemberViewModel>> GetAllMembersAsync(CancellationToken ct = default)
        {
            var members = await _unitOfWork.GetRepository<Member>().GetALLAsync(ct: ct);

            if (!members.Any())
                return [];
            var memberViewModels = _mapper.Map< IEnumerable<MemberViewModel>>(members);
            return memberViewModels;

        }

        public async Task<MemberViewModel?> GetMemberDetailsAsync(int memberId, CancellationToken ct = default)
        {
            var member = await _unitOfWork.GetRepository<Member>().GetByIdAsync(memberId, ct);
            if (member == null)
                return null;

            var memberViewModel = _mapper.Map< MemberViewModel>(member);

            var membership = await _unitOfWork.GetRepository<Membership>().FirstOrDefaultAsync(M => M.MemberId == memberId && M.EndDate > DateTime.Now, ct: ct);
            if(membership != null)
            {
                var plan = await _unitOfWork.GetRepository<Plan>().GetByIdAsync(membership.PlanId, ct);
                memberViewModel.PlanName = plan?.Name!;
                memberViewModel.MembershipStartDate = membership.CreatedAt.ToString("yyyy-MM-dd");
                memberViewModel.MembershipEndDate = membership.EndDate.ToString("yyyy-MM-dd");
            }
            return memberViewModel; 
        }

        public async Task<HealthRecordViewModel?> GetMemberHealthRecordDetailsAsync(int memberId, CancellationToken ct = default)
        { 
            var healthRecord = await _unitOfWork.GetRepository<HealthRecord>().FirstOrDefaultAsync(H => H.MemberId == memberId, false, ct);
            if (healthRecord == null)
                return null;
            return _mapper.Map<HealthRecordViewModel>(healthRecord);
        }

        public async Task<MemberToUpdateViewModel?> GetMemberToUpdateAsync(int memberId, CancellationToken ct = default)
        {
            var member = await _unitOfWork.GetRepository<Member>().GetByIdAsync(memberId, ct);
            if (member == null)
                return null;
            return _mapper.Map<MemberToUpdateViewModel>(member);
        }
         
        public async Task<bool> RemoveMemberAsync(int memberId, CancellationToken ct = default)
        {
            var member = await _unitOfWork.GetRepository<Member>().GetByIdAsync(memberId, ct);
            if (member == null)
                return false;
            var futureSessions = await _unitOfWork.GetRepository<Booking>().AnyAsync(B => B.MemberId == memberId && B.Session.StartDate > DateTime.Now, ct);
            if (futureSessions)
                return false;
            _unitOfWork.GetRepository<Member>().DeleteAsync(member, ct);
            var result = await _unitOfWork.SaveChangesAsync(ct);
            return result > 0;
        }

        public async Task<bool> UpdateMemberDetailsAsync(int memberId, MemberToUpdateViewModel model, CancellationToken ct = default)
        {
            var member = await _unitOfWork.GetRepository<Member>().GetByIdAsync(memberId, ct);
            if (member == null)
                return false;

            var EmailExists = await _unitOfWork.GetRepository<Member>().AnyAsync(m => m.Email == model.Email && m.Id != memberId, ct);
            var PhoneExists = await _unitOfWork.GetRepository<Member>().AnyAsync(m => m.Phone == model.Phone && m.Id != memberId, ct);
            if (EmailExists || PhoneExists)
                return false;

            member.Name = model.Name;
            member.Email = model.Email;
            member.Phone = model.Phone;
            member.Address.BuildingNumber = model.BuildingNumber;
            member.Address.City = model.City; 
            member.Address.Street = model.Street;
            member.UpdatedAt = DateTime.Now;

            _unitOfWork.GetRepository<Member>().UpdateAsync(member, ct);
            var result = await _unitOfWork.SaveChangesAsync(ct);
            return result > 0;

        }

    }

}