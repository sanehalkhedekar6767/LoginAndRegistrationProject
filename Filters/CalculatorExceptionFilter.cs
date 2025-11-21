using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Mvc;



namespace LoginAndRegistrationProject.Filters
{
    public class CalculatorExceptionFilter:ExceptionFilterAttribute
    {
        public override void OnException(ExceptionContext context)
        {
            //base.OnException(actionExecutedContext);
            var ex = context.Exception;
            context.Result = new OkObjectResult(new { err = true, errDes = ex.Message });
        }
    }
}
