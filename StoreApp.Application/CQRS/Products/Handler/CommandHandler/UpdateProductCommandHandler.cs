using MediatR;
using StoreApp.Application.CQRS.Products.Command.Request;
using StoreApp.Application.CQRS.Products.Command.Response;
using StoreApp.Comman.GlobalResponse.Generics.ResponseModel;
using StoreApp.Repository.Comman;

namespace StoreApp.Application.CQRS.Products.Handler.CommandHandler;

class UpdateProductCommandHandler : IRequestHandler<UpdateProductCommandRequest, ResponseModel<UpdateProductCommandResponse>>
{
    private readonly IUnitOfWork _unitOfWork;

    public UpdateProductCommandHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }


    public async Task<ResponseModel<UpdateProductCommandResponse>> Handle(UpdateProductCommandRequest request, CancellationToken cancellationToken)
    {
        var product = await _unitOfWork.ProductRepository.GetByIdAsync(request.Id);

        if (product == null)
        {
            return new ResponseModel<UpdateProductCommandResponse>(
                new UpdateProductCommandResponse { Id = 0, Name = "Not Found" ,Price = 0});
        }

        product.Name = request.Name;
        product.Price = request.Price;
        product.CategoryId = request.CategoryId;

        _unitOfWork.ProductRepository.Update(product);

        await _unitOfWork.SaveChangesAsync();

        return new ResponseModel<UpdateProductCommandResponse>(
            new UpdateProductCommandResponse { Id = product.Id, Name = product.Name , Price = product.Price,CategoryId = product.CategoryId});
    }
}


