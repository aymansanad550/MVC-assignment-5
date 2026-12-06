using System.Linq.Expressions;
using GymManagementSystemG02.Contexts;
using GymManagementSystemG02.Entities;
using Microsoft.EntityFrameworkCore;

namespace GymManagementSystemG02.Repositories
{
    public class MembershipRepository : IMembershipRepository
    {
        private readonly GymDbContext _dbContext;

        public MembershipRepository(GymDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<IEnumerable<Membership>> GetAllAsync(CancellationToken ct = default)
            => await _dbContext.Memberships.AsNoTracking().ToListAsync(ct);

        public async Task<Membership?> GetByIdAsync(int id, CancellationToken ct = default)
            => await _dbContext.Memberships.FindAsync(new object[] { id }, ct);

        public async Task<int> AddAsync(Membership membership, CancellationToken ct = default)
        {
            _dbContext.Memberships.Add(membership);
            return await SaveAsync(ct);
        }

        public async Task<int> UpdateAsync(Membership membership, CancellationToken ct = default)
        {
            _dbContext.Memberships.Update(membership);
            return await SaveAsync(ct);
        }

        public async Task<int> DeleteAsync(Membership membership, CancellationToken ct = default)
        {
            _dbContext.Memberships.Remove(membership);
            return await SaveAsync(ct);
        }

        public async Task<bool> AnyAsync(Expression<Func<Membership, bool>> predicate, CancellationToken ct = default)
            => await _dbContext.Memberships.AnyAsync(predicate, ct);

        private async Task<int> SaveAsync(CancellationToken ct = default)
        {
            try
            {
                return await _dbContext.SaveChangesAsync(ct);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                return 0;
            }
        }
    }
}
