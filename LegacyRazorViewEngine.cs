using System.Web.Mvc;
namespace EventManagementSystemProject
{
    public class LegacyRazorViewEngine : RazorViewEngine
    {
        public override ViewEngineResult FindView(ControllerContext context, string viewName, string masterName, bool useCache)
        {
            if (string.Equals(context.RouteData.Values["controller"] as string, "Dashboard", System.StringComparison.OrdinalIgnoreCase) && viewName == "Reports") viewName = "ReportsView";
            return base.FindView(context, viewName, masterName, useCache);
        }

        public override ViewEngineResult FindPartialView(ControllerContext context, string partialViewName, bool useCache)
        {
            if (string.Equals(context.RouteData.Values["controller"] as string, "Dashboard", System.StringComparison.OrdinalIgnoreCase) && partialViewName == "Index") partialViewName = "DashboardIndex";
            return base.FindPartialView(context, partialViewName, useCache);
        }
    }
}
