
using ProductsAPI.Application.Abstractions.Messaging;
using ProductsAPI.Application.Products.Commands.CreateProduct;
using ProductsAPI.Application.Products.Commands.DeleteProduct;
using ProductsAPI.Application.Products.Commands.PatchProduct;
using ProductsAPI.Application.Products.Commands.UpdateProduct;
using ProductsAPI.Application.Products.Queries;

namespace ProductsAPI.Api.Endpoints;

/// <summary>Cuerpo del PUT (el id viaja en la ruta).</summary>
public sealed record UpdateProductRequest(string Name, string? Description, decimal Price, int Stock);

/// <summary>Cuerpo del PATCH: solo se modifican los campos enviados.</summary>
public sealed record PatchProductRequest(string? Name, string? Description, decimal? Price, int? Stock);

/// <summary>
/// La presentacion solo conoce ISender: GET -> Query; POST/PUT/PATCH/DELETE -> Command.
/// No sabe que handler se ejecuta, que behaviors lo envuelven ni que hay PostgreSQL detras.
/// </summary>
public static class ProductsEndpoints
{
    public static IEndpointRouteBuilder MapProductsEndpoints(this IEndpointRouteBuilder app)
    {
        // Permite agrupar endpoints que comparten una ruta base.
        var group = app.MapGroup("/v1/api/products").WithTags("Products");

        // ---------- Queries ----------

        // GET: Listar productos
        group.MapGet("/", async (string? search, ISender sender, CancellationToken ct)
                => TypedResults.Ok(await sender.Send(new GetProductsQuery(search), ct)))
            .WithName("GetProducts")
            .WithSummary("Lista los productos.")
            .WithDescription(
                "Obtiene el listado de productos registrados en el sistema. " +
                "Permite aplicar un filtro opcional por nombre mediante el parámetro 'search'. " +
                "Si no se proporciona el filtro, devuelve todos los productos.")
            ;

        // GET: Obtener producto por ID
        group.MapGet("/{id:int}", async (int id, ISender sender, CancellationToken ct)
                => TypedResults.Ok(await sender.Send(new GetProductByIdQuery(id), ct)))
            .WithName("GetProductById")
            .WithSummary("Obtiene un producto por ID.")
            .WithDescription(
                "Busca y devuelve los datos de un producto utilizando su identificador. " +
                "Si el producto no existe, devuelve una respuesta HTTP 404.")
            .ProducesProblem(StatusCodes.Status404NotFound);

        // ---------- Commands ----------

        // POST: Crear producto
        group.MapPost("/", async (CreateProductCommand command,
            ISender sender, CancellationToken ct) =>
        {
            var product = await sender.Send(command, ct);

            return TypedResults.CreatedAtRoute(
                product, "GetProductById", new { id = product.Id });
        })
            .WithName("CreateProduct")
            .WithSummary("Crea un producto.")
            .WithDescription(
                "Registra un nuevo producto con su nombre, descripción, precio y stock. " +
                "El nombre debe ser único y el precio y stock no pueden ser negativos. " +
                "Si la operación es exitosa, devuelve HTTP 201 con la ubicación del producto creado.")
            .ProducesValidationProblem();

        // PUT: Actualizar producto
        group.MapPut("/{id:int}", async (int id, UpdateProductRequest body, ISender sender, CancellationToken ct)
                => TypedResults.Ok(await sender.Send(
                    new UpdateProductCommand(id, body.Name, body.Description, body.Price, body.Stock), ct)))
            .WithName("UpdateProduct")
            .WithSummary("Actualiza completamente un producto.")
            .WithDescription(
                "Reemplaza los datos del producto identificado por el ID de la ruta. " +
                "Se deben enviar el nombre, la descripción, el precio y el stock. " +
                "El nombre debe ser único y el precio y stock no pueden ser negativos. " +
                "Si el producto no existe, devuelve HTTP 404.")
            .ProducesValidationProblem()
            .ProducesProblem(StatusCodes.Status404NotFound);

        // PATCH: Actualizar parcialmente un producto
        group.MapPatch("/{id:int}", async (int id, PatchProductRequest body, ISender sender, CancellationToken ct)
                => TypedResults.Ok(await sender.Send(
                    new PatchProductCommand(id, body.Name, body.Description, body.Price, body.Stock), ct)))
            .WithName("PatchProduct")
            .WithSummary("Modifica parcialmente un producto.")
            .WithDescription(
                "Actualiza únicamente los campos enviados en la solicitud. " +
                "Los campos no proporcionados mantienen sus valores actuales. " +
                "Se debe enviar al menos un campo para modificar. " +
                "Si el producto no existe, devuelve HTTP 404.")
            .ProducesValidationProblem()
            .ProducesProblem(StatusCodes.Status404NotFound);

        // DELETE: Eliminar producto
        group.MapDelete("/{id:int}", async (int id, ISender sender, CancellationToken ct) =>
        {
            await sender.Send(new DeleteProductCommand(id), ct);
            return TypedResults.NoContent();
        })
            .WithName("DeleteProduct")
            .WithSummary("Elimina un producto.")
            .WithDescription(
                "Elimina permanentemente el producto identificado por el ID de la ruta. " +
                "Si la operación es exitosa, devuelve HTTP 204 sin contenido. " +
                "Si el producto no existe, devuelve HTTP 404.")
            .ProducesProblem(StatusCodes.Status404NotFound);

        return app;
    }
}
