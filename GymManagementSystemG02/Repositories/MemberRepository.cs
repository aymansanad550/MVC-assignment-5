using GymManagementSystemG02.Contexts;
using GymManagementSystemG02.Entities;
using Microsoft.EntityFrameworkCore;

namespace GymManagementSystemG02.Repositories
{
    public class MemberRepository : IMemberRepository
    {
        private readonly GymDbContext _dbContext;

        public MemberRepository(GymDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<IEnumerable<Member>> GetAllAsync(CancellationToken ct = default)
            => await _dbContext.Members.AsNoTracking().OrderBy(M => M.Name).ToListAsync(ct);

        public async Task<Member?> GetByIdAsync(int id, CancellationToken ct = default)
            => await _dbContext.Members.FindAsync(new object[] { id }, ct);

        public async Task<Member?> GetByIdWithMembershipsAsync(int id, CancellationToken ct = default)
            => await _dbContext.Members
                         .Include(M => M.Memberships)
                         .ThenInclude(MS => MS.Plan)
                         .FirstOrDefaultAsync(M => M.Id == id, ct);

        public async Task<int> AddAsync(Member member, CancellationToken ct = default)
        {
            _dbContext.Members.Add(member);
            return await _dbContext.SaveChangesAsync(ct);
        }

        public async Task<int> UpdateAsync(Member member, CancellationToken ct = default)
        {
            _dbContext.Members.Update(member);
            return await _dbContext.SaveChangesAsync(ct);
        }

        public async Task<int> DeleteAsync(Member member, CancellationToken ct = default)
        {
            _dbContext.Members.Remove(member);
            return await _dbContext.SaveChangesAsync(ct);
        }

        public async Task<bool> IsEmailUsedAsync(string email, int? exceptId = null, CancellationToken ct = default)
            => await _dbContext.Members.AnyAsync(M => M.Email == email && M.Id != exceptId, ct);

        public async Task<bool> IsPhoneUsedAsync(string phone, int? exceptId = null, CancellationToken ct = default)
            => await _dbContext.Members.AnyAsync(M => M.Phone == phone && M.Id != exceptId, ct);
    }
}
