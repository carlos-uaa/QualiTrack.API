using AutoMapper;
using DigitalPIR.Server.DTOs;
using DigitalPIR.Server.Models;

namespace DigitalPIR.Server
{
    public class AutoMapperProfile : Profile
    {
        public AutoMapperProfile()
        {
            CreateMap<Users, UserDto>();
            CreateMap<UserDto, Users>();

            CreateMap<CompanyDataFlags, CompanyFlagsDto>();
            CreateMap<CompanyFlagsDto, CompanyDataFlags>();

            CreateMap<ContactGroup, ContactGroupDto>();
            CreateMap<ContactGroupDto, ContactGroup>();

            CreateMap<Supplier, SupplierDto>();
            CreateMap<SupplierDto, Supplier>();

            CreateMap<PartMaster, PartsDto>();
            CreateMap<PartsDto, PartMaster>();

            CreateMap<Notification, NotificationsDTO>();
            CreateMap<NotificationsDTO, Notification>();
        }
    }
}
