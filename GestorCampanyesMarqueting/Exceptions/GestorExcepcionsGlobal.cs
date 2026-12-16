using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using static GestorCampanyesMarqueting.Exceptions.GestorCampanyesMarqueting;

namespace GestorCampanyesMarqueting.Exceptions
{
    public class GestorExcepcionsGlobal : IExceptionHandler
    {
        private readonly IProblemDetailsService _problemDetailsService;

        public GestorExcepcionsGlobal(IProblemDetailsService problemDetailsService)
        {
            _problemDetailsService = problemDetailsService;
        }
 

        public async ValueTask<bool> TryHandleAsync(
            HttpContext context, Exception exception, CancellationToken cancellationToken)
        {
            var (status, titol) = exception switch
            {
                CampanyaNoTrobadaException => (StatusCodes.Status404NotFound, "Campanya no trobada"),
                EstatNoValidException => (StatusCodes.Status400BadRequest, "Estat no vàlid"),
                ImportNoValidException => (StatusCodes.Status400BadRequest, "Import no vàlid"),
                OperacioNoPermesaException => (StatusCodes.Status409Conflict, "Operació no permesa"),
                _ => (StatusCodes.Status500InternalServerError, "Error intern")
                
            };

            context.Response.StatusCode = status;

            return await _problemDetailsService.TryWriteAsync(new ProblemDetailsContext
            {
                HttpContext = context,
                Exception = exception,
                ProblemDetails = new ProblemDetails
                {
                    Status = status,
                    Title = titol,
                    // En un 500 no mostrem el missatge intern al client
                    Detail = status == 500 ? "S'ha produït un error inesperat." : exception.Message
                }
            });
        }

    }
}
