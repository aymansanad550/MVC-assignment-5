using GymManagementSystemG02.Contexts;
using GymManagementSystemG02.Entities;
using Microsoft.EntityFrameworkCore;

namespace GymManagementSystemG02.Repositories
{
    public class PlanRepository : IPlanRepository
    {
        private readonly GymDbContext _dbContext;

        public PlanRepository(GymDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<IEnumerable<Plan>> GetAllAsync(CancellationToken ct = default)
            => await _dbContext.Plans.AsNoTracking().OrderBy(P => P.DurationDays).ToListAsync(ct);

        public async Task<Plan?> GetPlanByIdAsync(int id, CancellationToken ct = default)
            => await _dbContext.Plans.FindAsync(new object[] { id }, ct);

        public async Task<int> UpdateAsync(Plan plan, CancellationToken ct = default)
        {
            _dbContext.Plans.Update(plan);
            return await _dbContext.SaveChangesAsync(ct);
        }
    }
}
