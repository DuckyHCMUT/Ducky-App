using AutoMapper;
using DuckyApp.Domain;
using DuckyApp.Dtos.RequestDto;
using DuckyApp.Dtos.ResponseDto;

namespace DuckyApp.Business.MappingProfiles;

public class ShipmentProfile : Profile
{
    public ShipmentProfile()
    {
        CreateMap<CreateShipmentRequestDto, Shipment>(MemberList.Source)
            .ForSourceMember(s => s.OrderIds, o => o.DoNotValidate()); // 注文はサービスで設定する
        CreateMap<UpdateShipmentRequestDto, Shipment>(MemberList.Source)
            .ForSourceMember(s => s.OrderIds, o => o.DoNotValidate()); // 注文はサービスで設定する

        CreateMap<Shipment, ShipmentResponseDto>()
            .ForMember(d => d.Total, o => o.MapFrom(s =>
                (long)s.ServiceFee + s.OtherFee + s.InternationalShippingFee
                + s.Orders.Sum(x => (long)x.DomesticShippingFee + x.ServiceFee)
                + s.Orders.SelectMany(x => x.Items).Sum(x => (long)x.Subtotal)));
    }
}
