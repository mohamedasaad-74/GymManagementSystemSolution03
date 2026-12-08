using GymManagementSystem.Context;
using GymManagementSystem.Entities;
using GymManagementSystem.Repositores.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace GymManagementSystem.Repositores.Classes
{
    public class MemberRepository :GenericRepository<Member>, IMemberRepository
    {
        private readonly GymDbContext _dbContext;

        public MemberRepository(GymDbContext dbContext):base(dbContext) 
        {
            _dbContext = dbContext;
        }

       
        public async Task<Member?> GetMemberWithCurrentOrUpcomingMembershipAsync(int id, DateTime now, CancellationToken ct = default)
        {
            return await _dbContext.Members.AsNoTracking()
                .Include(m => m.MemberShips
                    .Where(ms => ms.EndDate > now)
                    .OrderBy(ms => ms.StartDate)
                    .Take(1))
                .ThenInclude(ms => ms.plan)
                .FirstOrDefaultAsync(m => m.Id == id, ct);
        }

        public Task<string> GetPhotoAsync(int nemberid, CancellationToken ct = default)
        {
         return _set.AsNoTracking().Where(m => m.Id == nemberid).Select(m => m.Photo).FirstOrDefaultAsync(ct);
        }
    }
        }
    
