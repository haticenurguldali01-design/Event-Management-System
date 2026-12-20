using System.Collections.Generic;
using Microsoft.AspNet.Identity;
using System.Linq;
using System.Reflection;
using System.Web;
using System.Web.Mvc;
using System.Web.Routing;

namespace EventManagementSystemProject
{
    public static class ViewHelper
    {
        public static int CurrentUserId(System.Security.Principal.IPrincipal user) { return int.Parse(user.Identity.GetUserId(), System.Globalization.CultureInfo.InvariantCulture); }

        public static IEnumerable<SelectListItem> SelectItems(IEnumerable<string> values)
        {
            return values.Select(value => new SelectListItem { Value = value, Text = value });
        }

        public static void PreserveFailure(TempDataDictionary temp, ViewDataDictionary view, params string[] keys)
        {
            foreach (var key in keys) { if (temp[key] != null) { view[key] = temp[key]; temp[key] = null; } }
        }

        public static string ActiveClass(this UrlHelper url, string action, string controller) { return string.Equals(url.RequestContext.RouteData.Values["action"] as string, action, System.StringComparison.OrdinalIgnoreCase) && string.Equals(url.RequestContext.RouteData.Values["controller"] as string, controller, System.StringComparison.OrdinalIgnoreCase) ? " active" : ""; }

        public static object RebindViewData(TempDataDictionary tempData, ViewDataDictionary viewData, BindingFlags includes)
        {
            foreach (var pair in tempData)
            {
                if (pair.Key != "Success" && pair.Key != "Error" && pair.Key != "Message") viewData[pair.Key] = pair.Value;
            }
            return null;
        }
    }
}

