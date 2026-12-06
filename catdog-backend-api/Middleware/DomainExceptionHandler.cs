using catdog_backend_domain.Exceptions;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;

namespace catdog_backend_api.Middleware
{
    public sealed class DomainExceptionHandler : IExceptionHandler
    {
        private readonly ILogger<DomainExceptionHandler> _logger;

        public DomainExceptionHandler(ILogger<DomainExceptionHandler> logger)
        {
            _logger = logger;
        }

        public async ValueTask<bool> TryHandleAsync(
            HttpContext httpContext,
            Exception exception,
            CancellationToken cancellationToken)
        {
            ProblemDetails problemDetails;

            if (exception is DomainException domainEx)
            {
                problemDetails = new ProblemDetails
                {
                    Status = domainEx.StatusCode,
                    Title = domainEx.Title,
                    Detail = domainEx.Message,
                    Instance = httpContext.Request.Path
                };
            }
            else
            {
                _logger.LogError(exception, "Erro inesperado ao processar {Path}", httpContext.Request.Path);
                problemDetails = new ProblemDetails
                {
                    Status = StatusCodes.Status500InternalServerError,
                    Title = "Erro interno no servidor",
                    Detail = "Ocorreu um erro inesperado ao processar sua solicitação.",
                    Instance = httpContext.Request.Path
                };
            }

            httpContext.Response.StatusCode = problemDetails.Status ?? StatusCodes.Status500InternalServerError;
            httpContext.Response.ContentType = "application/problem+json";
            await httpContext.Response.WriteAsJsonAsync(problemDetails, cancellationToken);
            return true;
        }
    }
}
