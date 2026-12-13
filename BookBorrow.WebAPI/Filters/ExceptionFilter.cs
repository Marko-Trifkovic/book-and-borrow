using BookBorrow.Model.Exceptions;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace BookBorrow.WebAPI.Filters;

// Isti oblik odgovora kao validacijske greške ([ApiController]): { "errors": { "kljuc": ["poruka"] } }, da klijent ima jedno mjesto za čitanje.
public class ExceptionFilter(ILogger<ExceptionFilter> logger) : IExceptionFilter
{
    public void OnException(ExceptionContext context)
    {
        var (statusCode, message) = context.Exception switch
        {
            BusinessException businessException => (StatusCodes.Status400BadRequest, businessException.Message),
            NotFoundException notFoundException => (StatusCodes.Status404NotFound, notFoundException.Message),
            _ => (StatusCodes.Status500InternalServerError, "Došlo je do greške na serveru. Pokušajte ponovo."),
        };

        if (statusCode == StatusCodes.Status500InternalServerError)
        {
            logger.LogError(context.Exception, "Neobrađena greška na {Path}", context.HttpContext.Request.Path);
        }

        context.Result = new JsonResult(new { errors = new Dictionary<string, string[]> { ["userError"] = [message] } })
        {
            StatusCode = statusCode,
        };
        context.ExceptionHandled = true;
    }
}
