using System.ComponentModel.DataAnnotations;
using System.Security;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace AureaApi.Filters;

/// <summary>
/// Excepción para indicar que el usuario autenticado no tiene permisos suficientes (403 Forbidden).
/// </summary>
public class ForbiddenAccessException : Exception
{
    public ForbiddenAccessException(string message = "No tienes permiso para realizar esta acción.")
        : base(message)
    {
    }
}

/// <summary>
/// Traduce excepciones de negocio y validación lanzadas por los servicios
/// a respuestas HTTP estándar en formato ProblemDetails (400, 401, 403, 404, 409).
/// </summary>
public class BusinessExceptionFilter : IExceptionFilter
{
    public void OnException(ExceptionContext context)
    {
        var (status, title) = context.Exception switch
        {
            ValidationException or ArgumentException => (StatusCodes.Status400BadRequest, "Datos inválidos"),
            UnauthorizedAccessException => (StatusCodes.Status401Unauthorized, "No autorizado"),
            ForbiddenAccessException or SecurityException => (StatusCodes.Status403Forbidden, "Sin permiso"),
            KeyNotFoundException => (StatusCodes.Status404NotFound, "Recurso no encontrado"),
            InvalidOperationException => (StatusCodes.Status409Conflict, "Conflicto con regla de negocio"),
            _ => (0, string.Empty)
        };

        if (status == 0) return;

        context.Result = new ObjectResult(new ProblemDetails
        {
            Status = status,
            Title = title,
            Detail = context.Exception.Message
        })
        {
            StatusCode = status
        };

        context.ExceptionHandled = true;
    }
}
