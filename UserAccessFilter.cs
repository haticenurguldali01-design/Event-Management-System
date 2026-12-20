using System.Security.Claims;
using System.Web;
using System.Web.Mvc;
using Microsoft.AspNet.Identity;
using Microsoft.AspNet.Identity.Owin;
using Microsoft.Owin.Security;
namespace EventManagementSystemProject
{
    public sealed class UserAccessFilter : ActionFilterAttribute
    {
        public override void OnActionExecuting(ActionExecutingContext context)
        {
            var principal = context.HttpContext.User;
            if (principal == null || !principal.Identity.IsAuthenticated) return;
            var owin = context.HttpContext.GetOwinContext();
            var manager = owin.GetUserManager<ApplicationUserManager>();
            int id;
            var user = int.TryParse(principal.Identity.GetUserId(), out id) ? manager.FindById(id) : null;
            var identity = principal.Identity as ClaimsIdentity;
            var stamp = identity == null ? null : identity.FindFirst(Constants.DefaultSecurityStampClaimType);
            if (user == null || !user.IsActive || stamp == null || stamp.Value != user.SecurityStamp
                || manager.IsInRole(id, "Admin") != principal.IsInRole("Admin"))
            {
                owin.Authentication.SignOut(DefaultAuthenticationTypes.ApplicationCookie);
                context.Result = new RedirectResult(UrlHelper.GenerateContentUrl("~/Account/Login", context.HttpContext));
            }
        }
    }
}