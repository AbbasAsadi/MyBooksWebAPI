using Microsoft.AspNetCore.Mvc;
using MyBooks.Data.Services.ViewModels;

namespace MyBooks.ActionResults;

public class CustomActionResult(CustomActionResultVM result) : IActionResult
{
    private readonly CustomActionResultVM _result = result;


    public async Task ExecuteResultAsync(ActionContext context)
    {
        var objectResult = new ObjectResult(_result.Exception ?? _result.Publisher as object)
        {
            StatusCode = _result.Exception != null ? StatusCodes.Status500InternalServerError : StatusCodes.Status200OK
        };
        await objectResult.ExecuteResultAsync(context);
    }
}