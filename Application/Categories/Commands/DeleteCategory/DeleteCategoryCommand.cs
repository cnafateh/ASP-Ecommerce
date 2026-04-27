using MediatR;

public record DeleteCategoryCommand(Guid Id) : IRequest<bool>;
