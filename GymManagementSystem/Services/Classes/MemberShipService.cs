using AutoMapper;
using GymManagementSystem.Entities;
using GymManagementSystem.Repositores.Classes;
using GymManagementSystem.Repositores.Interfaces;
using GymManagementSystem.Services.Interfaces;
using GymManagementSystem.ViewModels.MemberShips;

namespace GymManagementSystem.Services.Classes
{
    public class MemberShipService: IMemberShipService
    {
        private readonly IMemberShipRepository _memberShipRepository;
        private readonly IMapper _mapper;
        private readonly IPlanRepository _planRepository;
        private readonly IMemberRepository _memberRepository;

        public MemberShipService(IMemberShipRepository memberShipRepository, IMapper mapper,IPlanRepository planRepository,IMemberRepository memberRepository)
        {
            _memberShipRepository = memberShipRepository;
            _mapper = mapper;
            _planRepository = planRepository;
           _memberRepository = memberRepository;
        }

       
        public async Task<bool> CreateMemberShipAsync(CreateMembershipViewModel model, CancellationToken ct = default)
        { 
            if (!await _memberRepository.AnyAsync(m => m.Id == model.MemberId, ct))
                return false;

            var plan = await _planRepository.GetPlanByIdAsync(model.PlanId, ct);

            if (plan is null || !plan.IsActive)
                return false;

            var now = DateTime.Now;

            var startDate = model.StartDate ?? now;

            if (startDate.Date < now.Date)
                return false;
            var latestEndDate = await _memberShipRepository.GetLatestEndDaeAsync(model.MemberId, now,ct);
            
            if(latestEndDate.HasValue && startDate < latestEndDate.Value)
                startDate = latestEndDate.Value;
            var entity = new MemberShip
            {
                MemberId = model.MemberId,
                PlanId = model.PlanId,
                CreatedAt = now,
                StartDate = startDate,
                EndDate=startDate.AddDays(plan.DurationDays)


            };
            return await _memberShipRepository.AddAsync(entity,ct) > 0 ;
        }

        

        public async Task<IEnumerable<MemberShipViewModel>> GetAllMemberShipAsync(CancellationToken ct = default)
        {
           // await _memberShipRepository.GetAllMemberShipWithMemberandPlanAsync(m=>m.EndDate>DateTime.Now,ct:ct);
            var memberships = await _memberShipRepository.GetAllMemberShipWithMemberandPlanAsync(ct:ct);
            return _mapper.Map<IEnumerable<MemberShipViewModel>>(memberships);
        }

        public async Task<IEnumerable<MemberSelectListViewModel>> GetMembersForDropDownAsync(CancellationToken ct = default)
        {
          var now = DateTime.Now;
            var Members = await _memberRepository.GetAllAsync(ct);
            return _mapper.Map<IEnumerable<MemberSelectListViewModel>>(Members);
        }

        public async Task<IEnumerable<PlanSelectListViewModel>> GetPlansForDropDownAsync(CancellationToken ct = default)
        {
            var plans = await _planRepository.GetAllAsync(
                predicate: p => p.IsActive,
                Ct: ct
            );

            return _mapper.Map<IEnumerable<PlanSelectListViewModel>>(plans);
          }

        public async Task<bool> CancelMemberShipAsync(int memberId, CancellationToken ct = default)
        {
            var now = DateTime.Now;
            var membership = await _memberShipRepository.FirstOrDefaultAsync(m => m.MemberId == memberId && m.EndDate > now, tracking: true, ct: ct);

            if (membership is null) return false;

            int affected;

            if (membership.StartDate > now)
            {
                affected = await _memberShipRepository.DeleteAsync(membership, ct);
            }
            else
            {
                membership.EndDate = now;
                membership.UpdatedAt = now;

                affected = await _memberShipRepository.UpdateAsync(ct);
            }

            return affected > 0;
        }

    }
}


