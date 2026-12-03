
using ProductsAPI.Domain;
using ProductsAPI.Domain.Products;
using Microsoft.EntityFrameworkCore;
using Npgsql;

namespace ProductsAPI.Infrastructure.Persistence;

/// <summary>
/// 1. El núcleo (DbContext) + 2. Colecciones (DbSet).
/// También es la Unidad de Trabajo:
/// SaveChangesAsync confirma los cambios del comando en una sola transacción.
/// </summary>
public sealed class AppDbContext(
    DbContextOptions<AppDbContext> options
) : DbContext(options), IUnitOfWork
{
    // 2. Colección de productos.
    public DbSet<Product> Products => Set<Product>();

    // 3. Configuración (Fluent API):
    // carga las configuraciones del ensamblado.
    protected override void OnModelCreating(ModelBuilder modelBuilder)
        => modelBuilder.ApplyConfigurationsFromAssembly(
            typeof(AppDbContext).Assembly
        );

    // 4. Unidad de trabajo: confirma los cambios.
    public override async Task<int> SaveChangesAsync(
        CancellationToken cancellationToken = default)
    {
        try
        {
            return await base.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateException ex)
            when (ex.InnerException is PostgresException
            {
                SqlState: PostgresErrorCodes.UniqueViolation,
                ConstraintName: "ux_products_name_lower"
            })
        {
            // Carrera entre dos solicitudes concurrentes que
            // pasaron la validación previa: el índice único manda.
            throw new DomainException(
                "Ya existe un producto con ese nombre."
            );
        }
    }
}

