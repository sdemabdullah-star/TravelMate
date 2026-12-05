using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace TravelMate.Helpers
{
    // Only lets logged-in users (users that have a Session) reach the action.
    public class RequireLoginAttribute : ActionFilterAttribute
    {
        public override void OnActionExecuting(ActionExecutingContext context)
        {
            int? userId = context.HttpContext.Session.GetInt32("UserId");

            if (userId == null)
            {
                var request = context.HttpContext.Request;
                string returnUrl = request.Path + request.QueryString;

                context.Result = new RedirectToActionResult("Login", "Account", new { returnUrl = returnUrl });
            }

            base.OnActionExecuting(context);
        }
    }
}
