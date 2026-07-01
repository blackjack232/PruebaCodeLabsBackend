namespace EventManagement.Application.Mappings;

using AutoMapper;
using EventManagement.Domain.Entities;
using EventManagement.Application.DTOs.Registrations;

public class RegistrationProfile : Profile
{
    public RegistrationProfile()
    {
        CreateMap<Registration, RegistrationDto>()
            .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.Id))
            .ForMember(dest => dest.EventId, opt => opt.MapFrom(src => src.EventId))
            .ForMember(dest => dest.UserId, opt => opt.MapFrom(src => src.UserId))
            .ForMember(dest => dest.Status, opt => opt.MapFrom(src => src.Status.ToString()))
            .ForMember(dest => dest.RegistrationDate, opt => opt.MapFrom(src => src.CreatedAt));

        CreateMap<Registration, RegistrationSummaryDto>()
            .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.Id))
            .ForMember(dest => dest.EventName, opt => opt.MapFrom(src => src.Event.Title))
            .ForMember(dest => dest.Status, opt => opt.MapFrom(src => src.Status.ToString()))
            .ForMember(dest => dest.RegistrationDate, opt => opt.MapFrom(src => src.CreatedAt));
    }
}
