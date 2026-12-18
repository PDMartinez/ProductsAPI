
using FluentValidation;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Npgsql;
using ProductsAPI.Api.Middleware;
using ProductsAPI.Application.Common;
using ProductsAPI.Domain;

namespace ProductsAPI.Api.ExceptionHandling;

public sealed class GlobalExceptionHandler(IProblemDetailsService problemDetails, ILogger<GlobalExceptionHandler> logger) : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(HttpContext context, Exception exception, CancellationToken ct)
    {
        ProblemDetails problem = exception switch
        {
            ValidationException ve => new HttpValidationProblemDetails(
                ve.Errors.GroupBy(e => e.PropertyName)
                    .ToDictionary(g => g.Key,
                        g => g.Select(e => e.ErrorMessage).ToArray()))
            {
                Status = StatusCodes.Status400BadRequest,
                Title = "Datos de entrada invalidos"
            },

            BadHttpRequestException bad => new ProblemDetails
            {
                Status = bad.StatusCode,
                Title = "Solicitud invalida",
                Detail = bad.Message
            },

            NotFoundException => new ProblemDetails
            {
                Status = StatusCodes.Status404NotFound,
                Title = "Recurso no encontrado",
                Detail = exception.Message
            },

            DomainException => new ProblemDetails
            {
                Status = StatusCodes.Status400BadRequest,
                Title = "Solicitud invalida",
                Detail = exception.Message
            },

            DbUpdateException
            {
                InnerException: PostgresException
                {
                    SqlState: PostgresErrorCodes.UniqueViolation
                }
            } => new ProblemDetails
            {
                Status = StatusCodes.Status400BadRequest,
                Title = "Solicitud invalida",
                Detail = "Ya existe un producto con ese nombre."
            },

            _ when EsFallaDeConexion(exception) => new ProblemDetails
            {
                Status = StatusCodes.Status503ServiceUnavailable,
                Title = "Base de datos no disponible"
            },

            _ => new ProblemDetails
            {
                Status = StatusCodes.Status500InternalServerError,
                Title = "Error interno"
            }
        };

        if (problem.Status >= StatusCodes.Status500InternalServerError)
        {
            logger.LogError(
                exception,
                "{ErrorTitle}: {ExceptionType}",
                problem.Title,
                exception.GetType().Name);
        }
        else
        {
            context.Items[RequestLoggingMiddleware.ErrorItemKey] =
                $"| {problem.Title}: {Resumen(exception, problem)}";

            logger.LogWarning(
                "Excepcion {ExceptionType} traducida a {StatusCode}",
                exception.GetType().Name,
                problem.Status);
        }

        context.Response.StatusCode = problem.Status!.Value;

        return await problemDetails.TryWriteAsync(
            new ProblemDetailsContext
            {
                HttpContext = context,
                Exception = exception,
                ProblemDetails = problem
            });
    }

    private static string Resumen(
        Exception exception,
        ProblemDetails problem) => exception switch
        {
            ValidationException ve => string.Join("; ",
                ve.Errors.Select(e =>
                    $"{e.PropertyName}: {e.ErrorMessage}")),

            _ => problem.Detail ?? exception.Message
        };

    private static bool EsFallaDeConexion(Exception exception)
    {
        for (var ex = exception; ex is not null; ex = ex.InnerException)
        {
            if (ex is NpgsqlException and not PostgresException)
                return true;
        }

        return false;
    }
}
