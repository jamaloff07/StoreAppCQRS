using MediatR;
using StoreApp.Application.CQRS.Products.Query.Response;
using StoreApp.Comman.GlobalResponse.Generics.ResponseModel;

namespace StoreApp.Application.CQRS.Products.Query.Request;

public class GetByIdProductQueryRequest : IRequest<ResponseModel<GetByIdProductQueryResponse>>
{
    public int Id { get; set; }

}
