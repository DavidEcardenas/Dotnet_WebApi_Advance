using AutoMapper;
using Microsoft.EntityFrameworkCore;
using MyVaccine.WebApi.Dtos;
using MyVaccine.WebApi.Dtos.Allergy;
using MyVaccine.WebApi.Dtos.Dependent;
using MyVaccine.WebApi.Dtos.FamilyGroup;
using MyVaccine.WebApi.Dtos.Vaccine;
using MyVaccine.WebApi.Models;

namespace MyVaccine.WebApi.Configurations.AutoMapperProfiles
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            // Mapeo de Dependents
            CreateMap<Dependent, DependentRequestDto>().ReverseMap();
            CreateMap<Dependent, DependentResponseDto>()
                .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.DependentId)).ReverseMap();

            // Mapeo de Allergies
            CreateMap<Allergy, AllergyRequestDto>().ReverseMap();
            CreateMap<Allergy, AllergyResponseDto>()
                .ForMember(dest => dest.AllergyId, opt => opt.MapFrom(src => src.AllergyId)).ReverseMap();

            // Mapeo de FamilyGroups 
            CreateMap<FamilyGroup, FamilyGroupRequestDto>()
                .ForMember(dest => dest.UserIds, opt => opt.Ignore()) 
                .ReverseMap();

            // Mapeo de FamilyGroups - VERSIÓN CORRECTA
            CreateMap<FamilyGroup, FamilyGroupRequestDto>()
                .ForMember(dest => dest.UserIds, opt => opt.Ignore()) 
                .ReverseMap()
                .ForMember(dest => dest.Users, opt => opt.Ignore());

            CreateMap<FamilyGroup, FamilyGroupResponseDto>()
                .ForMember(dest => dest.FamilyGroupId, opt => opt.MapFrom(src => src.FamilyGroupId))
                .ForMember(dest => dest.Name, opt => opt.MapFrom(src => src.Name))
                .ForMember(dest => dest.UserIds, opt => opt.MapFrom(src => src.Users != null ? src.Users.Select(u => u.UserId).ToList() : new List<int>()));

            // Mapeo de Vaccines
            CreateMap<Vaccine, VaccineRequestDto>()
                .ForMember(dest => dest.CategoryIds, opt => opt.Ignore())
                .ReverseMap()
                .ForMember(dest => dest.Categories, opt => opt.Ignore());

            CreateMap<Vaccine, VaccineResponseDto>()
                .ForMember(dest => dest.VaccineId, opt => opt.MapFrom(src => src.VaccineId))
                .ForMember(dest => dest.Name, opt => opt.MapFrom(src => src.Name))
                .ForMember(dest => dest.RequiresBooster, opt => opt.MapFrom(src => src.RequiresBooster))
                .ForMember(dest => dest.CategoryIds, opt => opt.MapFrom(src => src.Categories != null ? src.Categories.Select(c => c.VaccineCategoryId).ToList() : new List<int>()));


        }
    }
}