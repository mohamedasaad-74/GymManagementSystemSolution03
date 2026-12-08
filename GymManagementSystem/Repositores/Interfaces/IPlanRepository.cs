using GymManagementSystem.Entities;
using System.Linq.Expressions;

namespace GymManagementSystem.Repositores.Interfaces
{
    public interface IPlanRepository
    {

        Task<IEnumerable<Plan>> GetAllAsync(Expression<Func<Plan,bool>>?predicate,CancellationToken Ct = default);
        Task<Plan?> GetPlanByIdAsync(int id, CancellationToken ct = default);
        Task<int> UpdateAsync(CancellationToken ct);
    }
}
