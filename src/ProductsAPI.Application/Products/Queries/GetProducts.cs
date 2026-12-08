using ProductsAPI.Application.Abstractions.Data;
using ProductsAPI.Application.Abstractions.Messaging;

namespace ProductsAPI.Application.Products.Queries;

public sealed record GetProductsQuery(string? Search) : IQuery<IReadOnlyList<ProductResponse>>;// Representa la solicitud de consulta.

// Este es el Handler.Su responsabilidad es ejecutar la operación solicitada.
internal sealed class GetProductsQueryHandler(IProductsReadStore readStore)
    : IQueryHandler<GetProductsQuery, IReadOnlyList<ProductResponse>>
{
    // El Handler delega la consulta al servicio de lectura.
    public Task<IReadOnlyList<ProductResponse>> Handle(GetProductsQuery query, CancellationToken ct)
        => readStore.ListAsync(query.Search, ct);
}
