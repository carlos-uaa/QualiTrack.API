using AutoMapper;
using DigitalPIR.Server.DTOs;
using DigitalPIR.Server.DTOs.UserNotFound;
using DigitalPIR.Server.Migrations;
using DigitalPIR.Server.Models;
using DigitalPIR.Server.Models.PIR_Models;

namespace DigitalPIR.Server
{
    public class AutoMapperProfile : Profile
    {
        public AutoMapperProfile()
        {
            CreateMap<Users, UserDto>();
            CreateMap<UserDto, Users>();

            CreateMap<AlertTimeLimit, AlertTimeLimitDto>();
            CreateMap<AlertTimeLimitDto, AlertTimeLimit>();

            CreateMap<Areas, AreasDto>();
            CreateMap<AreasDto, Areas>();

            CreateMap<CompanyDataFlags, CompanyFlagsDto>();
            CreateMap<CompanyFlagsDto, CompanyDataFlags>();

            CreateMap<ContactGroup, ContactGroupDto>();
            CreateMap<ContactGroupDto, ContactGroup>();

            CreateMap<Locations, LocationsDto>();
            CreateMap<LocationsDto, Locations>();
            
            CreateMap<SortingReports, SortingReportDto>();
            CreateMap<SortingReportDto, SortingReports>();

            CreateMap<PIR_ActionHistory, ActionHistoryDto>().ReverseMap();
            CreateMap<ActionHistoryDto, PIR_ActionHistory>();

            CreateMap<Supplier, SupplierDto>();
            CreateMap<SupplierDto, Supplier>().ForMember(p=>p.Contacts, opt=>opt.Ignore());

            CreateMap<PartMaster, PartsDto>();
            CreateMap<PartsDto, PartMaster>().ForSourceMember(x => x.PartID, opt => opt.DoNotValidate());

            CreateMap<FaultyPart, FaultyPartsDTO>();
            CreateMap<FaultyPartsDTO, FaultyPart>();

            CreateMap<Notification, NotificationsDTO>();
            CreateMap<NotificationsDTO, Notification>();

            CreateMap<Notification, NotificacionWMessageDto>();
            CreateMap<NotificacionWMessageDto, Notification>();

            CreateMap<PIR, PirDto>().ReverseMap();
            CreateMap<PIR, PirEditDto>().ReverseMap();
            CreateMap<PirDto, PIR>().ForMember(p=>p.Resources, opt=>opt.UseDestinationValue())
                                    .ForMember(p=>p.PIRID, opt=>opt.UseDestinationValue())
                                    .ForMember(p=>p.Parts, opt=>opt.UseDestinationValue());

            CreateMap<ReviewedParts, ReviewedPartsDto>();
            CreateMap<ReviewedPartsDto, ReviewedParts>();

            CreateMap<PartsTally, PartsTallyDto>();
            CreateMap<PartsTallyDto, PartsTally>();

            CreateMap<OverseasSupplierInformation, OverseasSupplierInformationDto>();
            CreateMap<OverseasSupplierInformationDto, OverseasSupplierInformation>();

            CreateMap<UsersNotFound, UserNotFoundWithNavigationDetails>().ReverseMap();
            CreateMap<UsersNotFound, UserNotFoundForCreation>().ReverseMap();
            CreateMap<UsersNotFound, UserNotFoundForUpdateDto>().ReverseMap();
        }
    }
}
