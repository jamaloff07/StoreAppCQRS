using global::StoreApp.Comman.GlobalResponse.Generics.ResponseModel;
using global::StoreApp.Repository.Comman;
using MediatR;
using StoreApp.Application.CQRS.Products.Command.Response;

namespace StoreApp.Application.CQRS.Products.Handler.CommandHandler;

public class DeleteProductCommandHandler : IRequestHandler<DeleteProductCommandRequest, ResponseModel<DeleteProductCommandResponse>>
{
    private readonly IUnitOfWork _unitOfWork;

    public DeleteProductCommandHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<ResponseModel<DeleteProductCommandResponse>> Handle(DeleteProductCommandRequest request, CancellationToken cancellationToken)
    {
        var product = await _unitOfWork.ProductRepository.GetByIdAsync(request.Id);
        var response1 = new DeleteProductCommandResponse
        {
            Id = 0,
            Name = "Not Found"
        };
        if (product == null)
        {
            return new ResponseModel<DeleteProductCommandResponse>(response1);
        }

        _unitOfWork.ProductRepository.Delete(product.Id);
        await _unitOfWork.SaveChangesAsync();

        var response = new DeleteProductCommandResponse
        {
            Id = product.Id,
            Name = product.Name
        };

        return new ResponseModel<DeleteProductCommandResponse>(response);
    }
}

