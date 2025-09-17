using System.Net;
using Microsoft.AspNetCore.Mvc;
using Shared.ErrorModels;

namespace E_Commerse.Factories;

public class ApiResponseFactory
{
    public static IActionResult CustomeValidationErorrResponse(ActionContext context)
    {
        var Errors = context.ModelState.Where(error => error.Value.Errors.Any()).Select(error =>
            new ValidationErrors()
            {
                Field = error.Key,
                Errors = error.Value.Errors.Select(error => error.ErrorMessage)
            });
        var Response = new ValidationErrorResponse()
        {
            StatusCode = (int)HttpStatusCode.BadRequest,
            ErorrMessage = "Validation Error",
            Errors = Errors
        };
        return new BadRequestObjectResult(Response);
    }
}