using MediatR;
using StoreApp.Application.CQRS.Products.Command.Response;
using StoreApp.Comman.GlobalResponse.Generics.ResponseModel;


public class DeleteProductCommandRequest : IRequest<ResponseModel<DeleteProductCommandResponse>>
{
    public int Id { get; set; }
}