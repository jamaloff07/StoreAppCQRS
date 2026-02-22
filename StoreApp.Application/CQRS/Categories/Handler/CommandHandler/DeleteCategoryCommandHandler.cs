using MediatR;
using StoreApp.Application.CQRS.Categories.Command.Request;
using StoreApp.Application.CQRS.Categories.Command.Response;
using StoreApp.Comman.GlobalResponse.Generics.ResponseModel;
using StoreApp.Domain.Entities;
using StoreApp.Repository.Comman;

namespace StoreApp.Application.CQRS.Categories.Handler.CommandHandler;

public class DeleteCategoryCommandHandler : IRequestHandler<DeleteCategoryCommandRequest, ResponseModel<DeleteCategoryCommandResponse>>
{
    private readonly IUnitOfWork _unitOfWork;

    public DeleteCategoryCommandHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<ResponseModel<DeleteCategoryCommandResponse>> Handle(DeleteCategoryCommandRequest request, CancellationToken cancellationToken)
    {
        var category = await _unitOfWork.CategoryRepository.GetByIdAsync(request.Id);
        var response1 = new DeleteCategoryCommandResponse
        {
            Id = 0,
            Name = "Not Found"
        };
        if (category == null)
        {
            return new ResponseModel<DeleteCategoryCommandResponse>(response1);
        }

        _unitOfWork.CategoryRepository.Delete(category.Id);
        await _unitOfWork.SaveChangesAsync();

        var response = new DeleteCategoryCommandResponse
        {
            Id = category.Id,
            Name = category.Name
        };

        return new ResponseModel<DeleteCategoryCommandResponse>(response);
    }
}

