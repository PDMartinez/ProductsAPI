using ProductsAPI.Application.Abstractions.Data;
using ProductsAPI.Application.Abstractions.Messaging;
using ProductsAPI.Application.Common;

namespace ProductsAPI.Application.Products.Queries;

public sealed record GetProductByIdQuery(int Id) : IQuery<ProductResponse>;

/// <summary>Lado de lectura: va directo al read store, no carga el agregado.</summary>
internal sealed class GetProductByIdQueryHandler(IProductsReadStore readStore)
    : IQueryHandler<GetProductByIdQuery, ProductResponse>
{
    public async Task<ProductResponse> Handle(GetProductByIdQuery query, CancellationToken ct)
        => await readStore.GetByIdAsync(query.Id, ct) ?? throw NotFoundException.Product(query.Id);
}
