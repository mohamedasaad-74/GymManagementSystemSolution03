using AutoMapper;
using GymManagementSystem.Entities;
using GymManagementSystem.ViewModels;
using GymManagementSystem.ViewModels.MemberShips;
using GymManagementSystem.ViewModels.MemberViewModels;

namespace GymManagementSystem.Profiles
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            MapMember();
            MapPlan();
            MapMemberShips()
        }

        private void MapMember()
        {
            CreateMap<Member, MemberViewModel>()
            .ForMember(Dest => Dest.Gender,
            options => options.MapFrom(src => src.Gender.ToString()));



            CreateMap<Member, MemberDetailsViewModel>()
                .ForMember(dest => dest.Address,
                    opt => opt.MapFrom(src => $"{src.Address.BuildingNumber} - {src.Address.Street} - {src.Address.City}"))
                .ForMember(dest => dest.PlanName,
                    opt => opt.MapFrom(src => src.MemberShips.Select(ms => ms.plan.Name).FirstOrDefault()))
                .ForMember(dest => dest.MembershipStartDate,
                    opt => opt.MapFrom(src => src.MemberShips.Any() ? src.MemberShips.First().StartDate.ToShortDateString() : null))
                .ForMember(dest => dest.MembershipEndDate,
                    opt => opt.MapFrom(src => src.MemberShips.Any() ? src.MemberShips.First().EndDate.ToShortDateString() : null));



            CreateMap<MemberCreateViewModel, Member>()
    .ForMember(dest => dest.Address,
        opt => opt.MapFrom(src => new Address
        {
            BuildingNumber = src.BuildingNumber,
            City = src.City,
            Street = src.Street
        }));

        }

        private void MapPlan()
        {
            CreateMap<Plan, PlanViewModel>();

            CreateMap<Plan, UpdatePlanViewModel>()
                   .ForMember(dest => dest.PlanName, opt => opt.MapFrom(src => src.Name));
        }

        private void MapMemberShips()
        {
            CreateMap<MemberShip, MemberShipViewModel>()
                .ForMember(dist=>dist.MemberName,opt=>opt.MapFrom(src=>src.Member.Name))
                .ForMember(dist => dist.PlanName, opt => opt.MapFrom(src => src.plan.Name))
        }
    }


}