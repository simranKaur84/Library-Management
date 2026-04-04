using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;

namespace LibraryManagementApiEF.Controllers
{
    [ApiController]
    public class ErrorController : ControllerBase
    {
        [AcceptVerbs("GET", "POST", "PUT", "DELETE", "PATCH")]
        [Route("/error")]
        public IActionResult HandleError()
        {
            var feature = HttpContext.Features.Get<IExceptionHandlerFeature>();
            var ex = feature?.Error;

            return Problem(
                title: "An unexpected error occurred.",
                detail: ex?.Message,
                statusCode: 500);
        }
    }
}