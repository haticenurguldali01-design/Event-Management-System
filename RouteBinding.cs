using System;
using System.Linq;
using System.Web.Mvc;
using System.Web.Routing;
using EventManagementSystemProject.Data;
namespace EventManagementSystemProject
{
    public class SameIdFilter : ActionFilterAttribute
    {
        public override void OnActionExecuting(ActionExecutingContext context)
        {
            object id; object suppliedId;
            if (context.ActionParameters.TryGetValue("id", out id) && context.RouteData.Values.TryGetValue("id", out suppliedId) && !object.Equals(Convert.ToString(id), Convert.ToString(suppliedId))) context.Result = new HttpNotFoundResult();
            foreach (var bound in context.ActionParameters)
                if (string.Equals(bound.Key, "model", StringComparison.OrdinalIgnoreCase) && bound.Value != null && id is int)
                {
                    var registrationId = bound.Value.GetType().GetProperty("RegistrationId");
                    if (registrationId != null && (int)registrationId.GetValue(bound.Value, null) != (int)id) context.Result = new HttpNotFoundResult();
                }
            var model = context.ActionParameters.Values.OfType<ViewModels.EditUserViewModel>().FirstOrDefault();
            if (context.RouteData.Values["action"] as string == "Edit" && model != null && id != null)
            {
                if (!(id is int) || model.Id != (int)id) context.Result = new HttpNotFoundResult();
            }
        }
    }
}
