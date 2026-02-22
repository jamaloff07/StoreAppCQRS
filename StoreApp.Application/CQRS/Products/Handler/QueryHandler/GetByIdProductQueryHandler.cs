using MediatR;
using StoreApp.Application.CQRS.Products.Query.Request;
using StoreApp.Application.CQRS.Products.Query.Response;
using StoreApp.Comman.GlobalResponse.Generics.ResponseModel;
using StoreApp.Repository.Comman;

namespace StoreApp.Application.CQRS.Products.Handler.QueryHandler;

class GetByIdProductQueryHandler : IRequestHandler<GetByIdProductQueryRequest, ResponseModel<GetByIdProductQueryResponse>>
{
    private readonly IUnitOfWork _unitOfWork;

    public GetByIdProductQueryHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<ResponseModel<GetByIdProductQueryResponse>> Handle(GetByIdProductQueryRequest request, CancellationToken cancellationToken)
    {
        var product = await _unitOfWork.ProductRepository.GetByIdAsync(request.Id);

        if (product == null)
        {
            return new ResponseModel<GetByIdProductQueryResponse>(
                new GetByIdProductQueryResponse { Id = 0, Name = "Not Found",Price=0 });
        }

        var response = new GetByIdProductQueryResponse
        {
            Id = product.Id,
            Name = product.Name,
            Price = product.Price
        };

        return new ResponseModel<GetByIdProductQueryResponse>(response);
    }

}
