using GymManagementSystem.ViewModels.MemberShips;

namespace GymManagementSystem.Services.Interfaces
{
    public interface IMemberShipService
    {
        Task<IEnumerable<MemberShipViewModel>> GetAllMemberShipAsync(CancellationToken ct = default);
        Task<IEnumerable<PlanSelectListViewModel>> GetPlansForDropDownAsync(CancellationToken ct = default);
        Task<IEnumerable<MemberSelectListViewModel>> GetMembersForDropDownAsync(CancellationToken ct = default);
        Task<bool> CreateMemberShipAsync(CreateMembershipViewModel model , CancellationToken ct = default);

        Task<bool> CancelMemberShipAsync(int memberId,CancellationToken ct= default);
    }
}
