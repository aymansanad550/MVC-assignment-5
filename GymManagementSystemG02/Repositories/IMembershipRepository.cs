using System.Linq.Expressions;
using GymManagementSystemG02.Entities;

namespace GymManagementSystemG02.Repositories
{
    public interface IMembershipRepository
    {
        Task<IEnumerable<Membership>> GetAllAsync(CancellationToken ct = default);
        Task<Membership?> GetByIdAsync(int id, CancellationToken ct = default);
        Task<int> AddAsync(Membership membership, CancellationToken ct = default);
        Task<int> UpdateAsync(Membership membership, CancellationToken ct = default);
        Task<int> DeleteAsync(Membership membership, CancellationToken ct = default);
        Task<bool> AnyAsync(Expression<Func<Membership, bool>> predicate, CancellationToken ct = default);
    }
}
