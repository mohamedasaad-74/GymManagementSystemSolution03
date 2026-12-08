using AutoMapper;
using GymManagementSystem.Entities;
using GymManagementSystem.ViewModels;
using GymManagementSystem.ViewModels.MemberShips;
using GymManagementSystem.ViewModels.MemberViewModels;
using GymManagementSystem.ViewModels.Trainers;

namespace GymManagementSystem.Profiles
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            MapMember();
            MapPlan();
            MapMemberShips();
            MapTrainer();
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
                .ForMember(dist => dist.MemberName, opt => opt.MapFrom(src => src.Member.Name))
                .ForMember(dist => dist.PlanName, opt => opt.MapFrom(src => src.plan.Name));
            CreateMap<Member, MemberSelectListViewModel>();
            CreateMap<Plan, PlanSelectListViewModel>();
        }

          private void MapTrainer()
        {
            CreateMap<Trainer, TrainerViewModel>()
                .ForMember(dest => dest.Specialties, opt => opt.MapFrom(src => src.specialties.ToString()))
                .ForMember(dest => dest.Address, opt => opt.MapFrom(src => $"{src.Address.BuildingNumber} - {src.Address.Street} - {src.Address.City}"));


            CreateMap<Trainer, TrainerDetailsViewModel>()
                .ForMember(dest => dest.Gender, opt => opt.MapFrom(src => src.Gender.ToString()))
                .ForMember(dest => dest.Specialties, opt => opt.MapFrom(src => src.specialties.ToString()))
                .ForMember(dest => dest.DateOfBirth, opt => opt.MapFrom(src => src.DateOfBirth.ToString("dd/MM/yyyy")))
                .ForMember(dest => dest.Address, opt => opt.MapFrom(src => $"{src.Address.BuildingNumber} - {src.Address.Street} - {src.Address.City}"))
                .ForMember(dest => dest.HiredDate, opt => opt.MapFrom(src => src.CreatedAt.ToString("dd MMM yyyy")));


            CreateMap<CreateTrainerViewModel, Trainer>()
    .AfterMap((src, dest) =>
    {
        dest.Address ??= new Address();
        dest.Address.BuildingNumber = src.BuildingNumber;
        dest.Address.City = src.City;
        dest.Address.Street = src.Street;
        dest.specialties = src.Specialties;
        dest.CreatedAt = DateTime.Now;
    });

            CreateMap<Trainer, UpdateTrainerViewModel>()
                .ForMember(dest => dest.BuildingNumber, opt => opt.MapFrom(src => src.Address.BuildingNumber))
                .ForMember(dest => dest.City, opt => opt.MapFrom(src => src.Address.City))
                .ForMember(dest => dest.Street, opt => opt.MapFrom(src => src.Address.Street));


            CreateMap<UpdateTrainerViewModel, Trainer>()
                .AfterMap((src, dest) =>
                {
                    dest.Address.BuildingNumber = src.BuildingNumber;
                    dest.Address.City = src.City;
                    dest.Address.Street = src.Street;
                    dest.UpdatedAt = DateTime.Now;
                })
                .ForMember(dest => dest.Name, opt => opt.Ignore());

        }
    }
}