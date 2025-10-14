using AutoMapper;
using Domain;
using DTOs.Response.PointTransaction;

namespace Services.Mapping;

public class PointTransactionProfile : Profile
{
    public PointTransactionProfile()
    {
        CreateMap<PointTransaction, PointTransactionDTO>();
    }
}
