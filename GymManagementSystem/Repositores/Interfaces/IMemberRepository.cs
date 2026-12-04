using GymManagementSystem.Entities;
using System.Linq.Expressions;

namespace GymManagementSystem.Repositores.Interfaces
{
    public interface IMemberRepository:IGenericRepository<Member>
    {
        
        Task<Member?> GetMemberWithCurrentOrUpcomingMembershipAsync(int id, DateTime now, CancellationToken ct = default);

        

    }
}