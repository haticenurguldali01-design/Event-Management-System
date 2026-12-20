using System.Web.Mvc;
namespace EventManagementSystemProject
{
    public sealed class ViewDataFilter : ActionFilterAttribute
    {
        public override void OnActionExecuting(ActionExecutingContext context)
        {
            foreach (var pair in context.Controller.TempData)
            {
                if (pair.Key != "Success" && pair.Key != "Error" && pair.Key != "Message") context.Controller.ViewData[pair.Key] = pair.Value;
            }
        }
    }
}
