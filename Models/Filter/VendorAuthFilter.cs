using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using FYP__MehfilBook_.Models;

public class VendorAuthFilter : ActionFilterAttribute
{
    public override void OnActionExecuting(ActionExecutingContext context)
    {
        var user = context.HttpContext.Session.GetString("vendor");
        Users? userdata = null;

        if (string.IsNullOrEmpty(user))
        {
            context.Result = new RedirectToActionResult("Auth", "Home", null);
        }
        else
        {
            userdata = JsonConvert.DeserializeObject<Users>(user);
            if (userdata == null || userdata.RoleId != 3)
            {
                context.Result = new RedirectToActionResult("Auth", "Home", null);
            }
        }

        base.OnActionExecuting(context);
    }
}
