/*using System;
using System.Collections.Generic;
using System.Text;*/

namespace ProductsAPI.Domain.Products;

/*internal class IProductRepository
{
}*/

/// Repositorio del lado de escritura.
/// Esta interfaz define las operaciones que necesitamos para administrar los productos almacenados.
/// 1- Crear el objeto: Product.Create(...) construye el producto y valida sus datos.
/// 2- Agregar al repositorio: _productRepository.Add(product) prepara el objeto para ser persistido.
/// 3- Guardar los cambios: await _unitOfWork.SaveChangesAsync(ct) confirma los cambios y EF Core los envía a PostgreSQL.

public interface IProductRepository
{
    Task<Product?> GetByIdAsync(
        int id,
        CancellationToken ct = default);

    Task<bool> ExistsByNameAsync(
        string name,
        int? excludeId = null,
        CancellationToken ct = default);

    void Add(Product product);

    void Remove(Product product);
}

/// <summary>
/// Confirma los cambios como una unidad.
/// </summary>
public interface IUnitOfWork
{
    Task<int> SaveChangesAsync(
        CancellationToken ct = default);
}

