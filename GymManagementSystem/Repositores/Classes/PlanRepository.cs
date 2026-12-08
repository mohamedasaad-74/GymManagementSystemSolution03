using GymManagementSystem.Context;
using GymManagementSystem.Entities;
using GymManagementSystem.Repositores.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace GymManagementSystem.Repositores.Classes
{
    public class PlanRepository : IPlanRepository

    {
        // private readonly GymDbContext _dbContext;
        private GymDbContext _dbContext;
        public PlanRepository(GymDbContext dbContext)
        {
            _dbContext = dbContext;
        }
        public async Task<IEnumerable<Plan>> GetAllAsync(Expression<Func<Plan, bool>>? predicate=null, CancellationToken Ct = default)
        {
            IQueryable<Plan> query = _dbContext.Plans;
            if (predicate is not  null) query = query.Where(predicate);
            return await query.ToListAsync(Ct);
        }

        public async Task<Plan?> GetPlanByIdAsync(int id, CancellationToken ct = default)
        {
            return await _dbContext.Plans.FindAsync([id], cancellationToken: ct);
        }

        public async Task<int> UpdateAsync(CancellationToken ct)
        {
            try
            {
                return await _dbContext.SaveChangesAsync(ct);
            }
            catch (DbUpdateException ex)
            {
                Console.WriteLine(ex);
                return 0;
            }
        }
    }
}