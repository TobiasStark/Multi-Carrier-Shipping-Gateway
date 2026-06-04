using Mapster;
using ShippingGateway.Application.DTOs;
using ShippingGateway.Domain;

namespace ShippingGateway.Application.Mapping;

public class ShipmentMappingProfile : IRegister
{
    public void Register(TypeAdapterConfig config)
    {
        config.NewConfig<CreateShipmentRequest, Shipment>()
            .Map(dest => dest.RecipientName, src => src.RecipientName)
            .Map(dest => dest.Country, src => src.Country)
            .Map(dest => dest.WeightKg, src => src.WeightKg)
            .Map(dest => dest.LengthCm, src => src.LengthCm)
            .Map(dest => dest.WidthCm, src => src.WidthCm)
            .Map(dest => dest.HeightCm, src => src.HeightCm);

        config.NewConfig<ShippingResult, CreateShipmentResponse>()
            .Map(dest => dest.Success, src => src.Success)
            .Map(dest => dest.TrackingNumber, src => src.TrackingNumber)
            .Map(dest => dest.Provider, src => src.Provider)
            .Map(dest => dest.Message, src => src.Message);
    }
}