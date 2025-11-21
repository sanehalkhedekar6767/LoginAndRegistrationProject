using Microsoft.AspNetCore.Mvc.Filters;
//using System.Web.Http.Filters;
using System.Web.Http.Controllers;

namespace LoginAndRegistrationProject.Filters
{
    public class ActionFilter:ActionFilterAttribute
    {
        public override void OnActionExecuting(ActionExecutingContext actionContext)
        {
            //base.OnActionExecuting(actionContext
            Console.WriteLine("Before Execuitng the Action");
        }
        public override void OnActionExecuted (ActionExecutedContext context)
        {
            //base.OnActionExecutes(actionExecutedContext);
            Console.WriteLine("After Execuitng the Action");
        }
    }
}
