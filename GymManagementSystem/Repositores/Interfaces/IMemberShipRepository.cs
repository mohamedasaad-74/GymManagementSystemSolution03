using GymManagementSystem.Entities;
using System.Linq.Expressions;

namespace GymManagementSystem.Repositores.Interfaces
{
    public interface IMemberShipRepository:IGenericRepository<MemberShip>
    {
        Task<List<MemberShip>> GetAllMemberShipWithMemberandPlanAsync(Expression<Func<MemberShip, bool>>? predicate = null, CancellationToken ct = default);
        Task<DateTime?>GetLatestEndDaeAsync(int memberId,DateTime now,CancellationToken ct = default);
    }
}
