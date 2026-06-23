using LandAggregator.Application.Common;
using LandAggregator.Domain.Common;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace LandAggregator.Api.Infrastructure;

/// <summary>
/// Maps domain / application exceptions to RFC 7807 ProblemDetails. Keeps controllers thin
/// and guarantees a consistent error contract (400 / 404 / 422 / 500).
/// </summary>
public sealed class ProblemDetailsExceptionHandler : IExceptionHandler
{
    private readonly IProblemDetailsService _problemDetails;
    private readonly ILogger<ProblemDetailsExceptionHandler> _logger;

    public ProblemDetailsExceptionHandler(
        IProblemDetailsService problemDetails, ILogger<ProblemDetailsExceptionHandler> logger)
    {
        _problemDetails = problemDetails;
        _logger = logger;
    }

    public async ValueTask<bool> TryHandleAsync(
        HttpContext httpContext, Exception exception, CancellationToken cancellationToken)
    {
        var problem = Map(exception);
        httpContext.Response.StatusCode = problem.Status ?? StatusCodes.Status500InternalServerError;

        if (problem.Status >= 500)
            _logger.LogError(exception, "Erreur non gérée : {Message}", exception.Message);
        else
            _logger.LogInformation("Requête refusée ({Status}) : {Message}", problem.Status, exception.Message);

        return await _problemDetails.TryWriteAsync(new ProblemDetailsContext
        {
            HttpContext = httpContext,
            Exception = exception,
            ProblemDetails = problem
        });
    }

    private static ProblemDetails Map(Exception exception)
    {
        switch (exception)
        {
            case InputValidationException validation:
                var details = new ProblemDetails
                {
                    Status = StatusCodes.Status400BadRequest,
                    Title = "Requête invalide",
                    Detail = validation.Message,
                    Type = "https://httpstatuses.com/400"
                };
                details.Extensions["errors"] = validation.Errors;
                return details;

            case NotFoundException notFound:
                return new ProblemDetails
                {
                    Status = StatusCodes.Status404NotFound,
                    Title = "Ressource introuvable",
                    Detail = notFound.Message,
                    Type = "https://httpstatuses.com/404"
                };

            case NotContiguousException notContiguous:
                var contiguity = new ProblemDetails
                {
                    Status = StatusCodes.Status422UnprocessableEntity,
                    Title = "Parcelles non contiguës",
                    Detail = notContiguous.Message,
                    Type = "https://httpstatuses.com/422"
                };
                contiguity.Extensions["breakingParcelIds"] = notContiguous.BreakingParcelIds;
                return contiguity;

            case DomainException domain:
                return new ProblemDetails
                {
                    Status = StatusCodes.Status422UnprocessableEntity,
                    Title = "Règle métier non respectée",
                    Detail = domain.Message,
                    Type = "https://httpstatuses.com/422"
                };

            default:
                return new ProblemDetails
                {
                    Status = StatusCodes.Status500InternalServerError,
                    Title = "Erreur interne",
                    Detail = "Une erreur inattendue est survenue.",
                    Type = "https://httpstatuses.com/500"
                };
        }
    }
}
