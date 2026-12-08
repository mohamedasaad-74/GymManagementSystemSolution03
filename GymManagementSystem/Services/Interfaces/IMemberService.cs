using GymManagementSystem.ViewModels.MemberViewModels;

namespace GymManagementSystem.Services.Interfaces
{
    public interface IMemberService
    {
        Task<IEnumerable<MemberViewModel>> GetAllMembersAsync(CancellationToken ct = default);
        Task<MemberDetailsViewModel?> GetMemberDetailsAsync(int memberId, CancellationToken ct = default);

        Task<bool> CreateMemberAsync(MemberCreateViewModel model, CancellationToken ct = default);
        Task<bool>RemoveMemberAsync(int memberId, CancellationToken ct = default);

        Task<string?>GetMemberPhotoAsync(int memberId, CancellationToken ct = default);
    }
}