using AutoMapper;
using DuckyApp.Domain;
using DuckyApp.Dtos.RequestDto;
using DuckyApp.Dtos.ResponseDto;

namespace DuckyApp.Business.MappingProfiles;

public class PurchaseOrderProfile : Profile
{
    public PurchaseOrderProfile()
    {
        // MemberList.Source: DTO側の項目がすべて使われているかを確認する
        CreateMap<CreatePurchaseOrderRequestDto, PurchaseOrder>(MemberList.Source);
        CreateMap<UpdatePurchaseOrderRequestDto, PurchaseOrder>(MemberList.Source);
        CreateMap<CreatePurchaseItemRequestDto, PurchaseItem>(MemberList.Source);

        CreateMap<PurchaseItem, PurchaseItemResponseDto>();
        CreateMap<PurchaseOrder, PurchaseOrderResponseDto>()
            .ForMember(d => d.Total, o => o.MapFrom(s =>
                s.Items.Sum(x => x.Subtotal) + s.DomesticShippingFee + s.ServiceFee));
    }
}