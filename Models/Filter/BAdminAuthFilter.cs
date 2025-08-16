using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using FYP__MehfilBook_.Models;

public class BAdminAuthFilter : ActionFilterAttribute
{
    public override void OnActionExecuting(ActionExecutingContext context)
    {
        var user = context.HttpContext.Session.GetString("b_admin");
        Users? userdata = null;

        if (string.IsNullOrEmpty(user))
        {
            context.Result = new RedirectToActionResult("Auth", "Home", null);
        }
        else
        {
            userdata = JsonConvert.DeserializeObject<Users>(user);
            if (userdata == null || userdata.RoleId != 2)
            {
                context.Result = new RedirectToActionResult("Auth", "Home", null);
            }
        }

        base.OnActionExecuting(context);
    }
}
