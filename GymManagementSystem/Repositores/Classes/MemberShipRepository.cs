using GymManagementSystem.Context;
using GymManagementSystem.Entities;
using GymManagementSystem.Repositores.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace GymManagementSystem.Repositores.Classes
{
    public class MemberShipRepository : GenericRepository<MemberShip>,IMemberShipRepository
    {
        private readonly GymDbContext _dbContext;

        public MemberShipRepository(GymDbContext dbContext):base(dbContext) 
        {

            _dbContext = dbContext;
        }

        public async Task<List<MemberShip>> GetAllMemberShipWithMemberandPlanAsync(Expression<Func<MemberShip, bool>>? predicate = null, CancellationToken ct = default)
        {
            IQueryable<MemberShip> query = _dbContext.MemberShips.AsNoTracking().Include(M => M.plan).Include(M => M.Member);

            if(predicate is not null) query= query.Where(predicate);
            return await query.OrderBy(m => m.StartDate).ToListAsync(ct);
        }

        public async Task<DateTime?> GetLatestEndDaeAsync(int memberId, DateTime now, CancellationToken ct = default)
        {
           return await _dbContext.MemberShips.Where(m=>m.MemberId == memberId&& m.EndDate>now).MaxAsync(m=>(DateTime?)m.EndDate);
        }
    }
}
