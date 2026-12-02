
namespace ProductsAPI.Domain;

/// Violación de una regla de negocio del dominio.

public class DomainException(string message) : Exception(message);
