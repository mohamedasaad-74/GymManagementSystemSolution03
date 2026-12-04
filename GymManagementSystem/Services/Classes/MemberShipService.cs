using AutoMapper;
using GymManagementSystem.Repositores.Interfaces;
using GymManagementSystem.Services.Interfaces;
using GymManagementSystem.ViewModels.MemberShips;

namespace GymManagementSystem.Services.Classes
{
    public class MemberShipService: IMemberShipService
    {
        private readonly IMemberShipRepository _memberShipRepository;
        private readonly IMapper _mapper;

        public MemberShipService(IMemberShipRepository _memberShipRepository,IMapper _mapper)
        {
            _memberShipRepository = memberShipRepository;
           _mapper = mapper;
        }

        public async Task<IEnumerable<MemberShipViewModel>> GetAllMemberShipAsync(CancellationToken ct = default)
        {
           // await _memberShipRepository.GetAllMemberShipWithMemberandPlanAsync(m=>m.EndDate>DateTime.Now,ct:ct);
            var memberships = await _memberShipRepository.GetAllMemberShipWithMemberandPlanAsync(ct:ct);
            return _mapper.Map<IEnumerable<MemberShipViewModel>>(memberships);
        }
    }
}
