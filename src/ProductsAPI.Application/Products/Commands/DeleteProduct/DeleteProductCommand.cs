using ProductsAPI.Application.Abstractions.Messaging;
using ProductsAPI.Application.Common;
using ProductsAPI.Domain.Products;

namespace ProductsAPI.Application.Products.Commands.DeleteProduct;

public sealed record DeleteProductCommand(int Id) : ICommand<Unit>;

internal sealed class DeleteProductCommandHandler(IProductRepository repository, IUnitOfWork unitOfWork)
    : ICommandHandler<DeleteProductCommand, Unit>
{
    public async Task<Unit> Handle(DeleteProductCommand command, CancellationToken ct)
    {
        var product = await repository.GetByIdAsync(command.Id, ct) ?? throw NotFoundException.Product(command.Id);

        repository.Remove(product);
        await unitOfWork.SaveChangesAsync(ct);

        return Unit.Value;
    }
}
