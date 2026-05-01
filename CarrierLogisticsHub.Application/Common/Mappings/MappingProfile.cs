using AutoMapper;
using CarrierLogisticsHub.Application.Carriers.DTOs;
using CarrierLogisticsHub.Application.Quotes.DTOs;
using CarrierLogisticsHub.Domain.Entities;

namespace CarrierLogisticsHub.Application.Common.Mappings;

/// <summary>
/// AutoMapper profile for entity to DTO mappings
/// </summary>
public class MappingProfile : Profile
{
    public MappingProfile()
    {
        CreateMap<Carrier, CarrierDto>();

        CreateMap<ShipmentQuote, ShipmentQuoteDto>()
            .ForMember(dest => dest.CarrierName, opt => opt.MapFrom(src => src.Carrier.Name));
    }
}
