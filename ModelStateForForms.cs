using System.Web.Mvc;
namespace EventManagementSystemProject
{
    // Applies the bound form to ViewData for ValidateAntiForgeryToken's model-state check.
    public class ValidateModelStateAttribute : ActionFilterAttribute
    {
        public override void OnActionExecuting(ActionExecutingContext filterContext)
        {
            var view = filterContext.Controller.ViewData;
            foreach (var pair in filterContext.ActionParameters)
            {
                if (pair.Value != null && !(pair.Value is string) && !pair.Value.GetType().IsValueType)
                {
                    view.Model = pair.Value;
                }
            }
        }
    }
}
