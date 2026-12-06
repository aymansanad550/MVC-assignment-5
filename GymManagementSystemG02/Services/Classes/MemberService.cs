using AutoMapper;
using GymManagementSystemG02.Entities;
using GymManagementSystemG02.Repositories;
using GymManagementSystemG02.Services.Interfaces;
using GymManagementSystemG02.ViewModels;

namespace GymManagementSystemG02.Services.Classes
{
    public class MemberService : IMemberService
    {
        private const string MembersFolder = "members";

        private readonly IMemberRepository _memberRepository;
        private readonly IAttachmentService _attachmentService;
        private readonly IMapper _mapper;

        public MemberService(IMemberRepository memberRepository, IAttachmentService attachmentService, IMapper mapper)
        {
            _memberRepository = memberRepository;
            _attachmentService = attachmentService;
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
            // Business rule: email and phone must be unique
            if (await _memberRepository.IsEmailUsedAsync(model.Email, null, ct) ||
                await _memberRepository.IsPhoneUsedAsync(model.Phone, null, ct))
                return false;

            var member = _mapper.Map<Member>(model);
            member.CreatedAt = DateTime.Now;
            member.JoinDate = DateTime.Now;
            member.Photo = string.Empty;

            // The photo is optional: upload it first, keep only the file name
            if (model.Photo is not null && model.Photo.Length > 0)
            {
                await using var stream = model.Photo.OpenReadStream();
                var fileName = await _attachmentService.UploadAsync(stream, model.Photo.FileName, MembersFolder, ct);

                if (fileName is null)
                    return false;   // not an image, too big, or empty

                member.Photo = fileName;
            }

            return await _memberRepository.AddAsync(member, ct) > 0;
        }

        public async Task<MemberToUpdateViewModel?> GetMemberToUpdateAsync(int id, CancellationToken ct = default)
        {
            var member = await _memberRepository.GetByIdAsync(id, ct);

            if (member is null)
                return null;

            return _mapper.Map<MemberToUpdateViewModel>(member);
        }

        public async Task<bool> UpdateMemberAsync(int id, MemberToUpdateViewModel model, CancellationToken ct = default)
        {
            var member = await _memberRepository.GetByIdAsync(id, ct);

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
            var member = await _memberRepository.GetByIdWithMembershipsAsync(id, ct);

            if (member is null)
                return false;

            // Business rule: a member with an active (or upcoming) membership can't be removed
            if (member.Memberships.Any(M => M.EndDate > DateTime.Now))
                return false;

            return await _memberRepository.DeleteAsync(member, ct) > 0;
        }
    }
}
