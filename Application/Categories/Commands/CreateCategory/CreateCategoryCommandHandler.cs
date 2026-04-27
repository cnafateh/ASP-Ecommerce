using Ecommerce.Domain.Entities;
using MediatR;
using Ecommerce.Application.Common.Interfaces;


public class CreateCategoryCommandHandler
    : IRequestHandler<CreateCategoryCommand, Guid>
{
    private readonly ICategoryRepository _repository;

    public CreateCategoryCommandHandler(ICategoryRepository repository)
    {
        _repository = repository;
    }

    public async Task<Guid> Handle(
        CreateCategoryCommand request,
        CancellationToken cancellationToken)
    {
        var category = new Category(request.Name, request.Description);

        await _repository.AddAsync(category);

        return category.Id;
    }
}
