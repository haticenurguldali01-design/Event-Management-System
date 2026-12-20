using EventManagementSystemProject;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Data.Entity;
using EventManagementSystemProject.Data;
using System.Web.Mvc;
using System.Web.Optimization;
using System.Web.Routing;

namespace EventManagementSystemProject
{
    public class MvcApplication : System.Web.HttpApplication
    {
        protected void Application_Start()
        {
            AreaRegistration.RegisterAllAreas();
            FilterConfig.RegisterGlobalFilters(GlobalFilters.Filters);
            RouteConfig.RegisterRoutes(RouteTable.Routes);
            EventManagementSystemProject.BundleConfig.RegisterBundles(BundleTable.Bundles);

            // First run: create the LocalDB database from the EF model and fill it with demo data.
            Database.SetInitializer(new InitialDatabase());
            using (var db = new ApplicationDbContext())
            {
                db.Database.Initialize(false);
            }
        }
    }
}