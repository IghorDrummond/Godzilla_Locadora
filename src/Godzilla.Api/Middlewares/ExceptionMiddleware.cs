using Godzilla.Domain.Exceptions;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.EntityFrameworkCore;
using Godzilla.Api.Helper;

namespace Godzilla.Api.Middlewares
{
    public class ExceptionMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<ExceptionMiddleware> _logger;
        const string c_contentType = "application/json";

        public ExceptionMiddleware(RequestDelegate next, ILogger<ExceptionMiddleware> logger)
        {
            this._next   = next;
            this._logger = logger;
        }

        public async Task InvokeAsync(HttpContext httpContext)
        {
            try
            {
                await this._next(httpContext);
            }catch(Exception ex)
            {
                int statusCode = ValueStatusCode(ex);

                if(statusCode > 499) this._logger.LogError(ex, "Erro interno do servidor.");

                httpContext.Response.ContentType = c_contentType;
                httpContext.Response.StatusCode  = statusCode;

                await httpContext.Response.WriteAsJsonAsync(
                    Resturned.Ret(
                        message: MensagemErro(ex, statusCode),
                        status:  statusCode
                    )
                );
            }
        }

        private static int ValueStatusCode(Exception ex)
        {
            return ex switch 
            {
                RegraNegocioException regra  => regra.statusCode,
                UnauthorizedAccessException  => StatusCodes.Status401Unauthorized,
                DbUpdateConcurrencyException => StatusCodes.Status403Forbidden,
                DbUpdateException            => StatusCodes.Status409Conflict,
                _  => StatusCodes.Status500InternalServerError  
            };
        }

        private static string MensagemErro(Exception ex, int statusCode)
        {
            if(statusCode > 499) return "Ocorreu uma inconsistência interna.";

            return ex is DbUpdateException && ex is not DbUpdateConcurrencyException
                ? "Registro conflita com dados já existentes."
                : ex.Message;
        }
    }
}