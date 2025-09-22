using ApplicationLayer;
using AutoMapper;
using Car.Model;
using Car.Model.Models;

namespace PresentationLayer.Mappings;

public class MappingProfile : Profile
{
    public MappingProfile()
    {
        CreateMap<CarModel, CarDto>()
            .ForMember(d => d.EngineBriefDtos, o => o.MapFrom(s => s.Engines));

        CreateMap<CreateCarDto, CarModel>()
            .ForMember(d => d.Engines, o => o.Ignore())
            .ForMember(d => d.Year, o => o.MapFrom(src => DateTime.SpecifyKind(src.Year, DateTimeKind.Utc)));
        CreateMap<UpdateCarDto, CarModel>()
            .ForMember(d => d.Engines, o => o.Ignore());

        CreateMap<EngineModel, EngineDto>().ReverseMap();
        CreateMap<EngineModel, EngineBriefDto>(); 
        CreateMap<EngineModel, CreateEngine>().ReverseMap();
        CreateMap<EngineModel, UpdateEngine>().ReverseMap();

        CreateMap<CustumerModel, CustumerDto>().ReverseMap();
        CreateMap<CustumerModel, CreateCustumerDto>().ReverseMap();
        CreateMap<CustumerModel, UpdateCustumerDto>().ReverseMap();

        CreateMap<CustumerProfileModel, CustumerProfileDto>().ReverseMap();
        CreateMap<CustumerProfileModel, CreateCustumerProfileDto>().ReverseMap();
        CreateMap<CustumerProfileModel, UpdateCustumerProfileDto>().ReverseMap();

        CreateMap<OrderModel, OrderDto>()
            .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.OrderId))
            .ForMember(dest => dest.Car, opt => opt.MapFrom(src => src.Car));
        CreateMap<OrderModel, CreateOrderDto>().ReverseMap();
        CreateMap<OrderModel, UpdateOrderDto>().ReverseMap();
        CreateMap<CarModel, CarBriefDto>()
            .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.Id))
            .ForMember(dest => dest.Name, opt => opt.MapFrom(src => src.ModelName))
            .ForMember(dest => dest.Brand, opt => opt.MapFrom(src => src.Name));
    }
}