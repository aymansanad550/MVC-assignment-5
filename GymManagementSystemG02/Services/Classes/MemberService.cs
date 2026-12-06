using AutoMapper;
using GymManagementSystemG02.Entities;
using GymManagementSystemG02.Repositories;
using GymManagementSystemG02.Services.Interfaces;
using GymManagementSystemG02.ViewModels;

namespace GymManagementSystemG02.Services.Classes
{
    public class MemberService : IMemberService
    {
        private readonly IMemberRepository _memberRepository;
        private readonly IMembershipRepository _membershipRepository;
        private readonly IMapper _mapper;

        public MemberService(IMemberRepository memberRepository, IMembershipRepository membershipRepository, IMapper mapper)
        {
            _memberRepository = memberRepository;
            _membershipRepository = membershipRepository;
            _mapper = mapper;
        }

        public async Task<IEnumerable<MemberViewModel>> GetAllMembersAsync(CancellationToken ct = default)
        {
            var members = await _memberRepository.GetAllAsync(ct);
            return _mapper.Map<IEnumerable<MemberViewModel>>(members);
        }

        public async Task<MemberDetailsViewModel?> GetMemberDetailsAsync(int id, CancellationToken ct = default)
        {
            var member = await _memberRepository.GetByIdWithMembershipsAsync(id, ct);

            if (member is null)
                return null;

            return _mapper.Map<MemberDetailsViewModel>(member);
        }

        public async Task<bool> CreateMemberAsync(CreateMemberViewModel model, CancellationToken ct = default)
        {
            // Business rule: the member must be at least 16 years old
            var minDateOfBirth = DateOnly.FromDateTime(DateTime.Today.AddYears(-16));
            if (model.DateOfBirth > minDateOfBirth)
                return false;

            // Business rule: email and phone must be unique
            if (await _memberRepository.IsEmailUsedAsync(model.Email, null, ct) ||
                await _memberRepository.IsPhoneUsedAsync(model.Phone, null, ct))
                return false;

            var member = _mapper.Map<Member>(model);
            member.CreatedAt = DateTime.Now;
            member.JoinDate = DateTime.Now;

            return await _memberRepository.AddAsync(member, ct) > 0;
        }

        public async Task<MemberToUpdateViewModel?> GetMemberToUpdateAsync(int id, CancellationToken ct = default)
        {
            var member = await _memberRepository.GetByIdAsync(id, ct: ct);

            if (member is null)
                return null;

            return _mapper.Map<MemberToUpdateViewModel>(member);
        }

        public async Task<bool> UpdateMemberAsync(int id, MemberToUpdateViewModel model, CancellationToken ct = default)
        {
            // tracking: true, because this entity is about to be updated and saved
            var member = await _memberRepository.GetByIdAsync(id, tracking: true, ct);

            if (member is null)
                return false;

            // Email and phone stay unique, ignoring this member's own values
            if (await _memberRepository.IsEmailUsedAsync(model.Email, id, ct) ||
                await _memberRepository.IsPhoneUsedAsync(model.Phone, id, ct))
                return false;

            _mapper.Map(model, member);        // onto the existing entity: untouched fields are kept
            member.UpdatedAt = DateTime.Now;

            return await _memberRepository.UpdateAsync(member, ct) > 0;
        }

        public async Task<MemberDetailsViewModel?> GetMemberToDeleteAsync(int id, CancellationToken ct = default)
            => await GetMemberDetailsAsync(id, ct);

        public async Task<bool> RemoveMemberAsync(int id, CancellationToken ct = default)
        {
            var member = await _memberRepository.GetByIdAsync(id, tracking: true, ct);

            if (member is null)
                return false;

            // Business rule: a member with an active (or upcoming) membership can't be removed
            if (await _membershipRepository.AnyAsync(MS => MS.MemberId == id && MS.EndDate > DateTime.Now, ct))
                return false;

            return await _memberRepository.DeleteAsync(member, ct) > 0;
        }
    }
}
