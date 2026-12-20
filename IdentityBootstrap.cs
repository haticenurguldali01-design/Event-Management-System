using System;
using System.IO;
using EventManagementSystemProject.Data;
namespace EventManagementSystemProject
{
    public static class IdentityBootstrap
    {
        public static void Ensure(string requestUser)
        {
            var data = AppDomain.CurrentDomain.GetData("DataDirectory") as string;
            var root = Path.Combine(string.IsNullOrEmpty(data) ? Path.Combine(System.Web.HttpRuntime.AppDomainAppPath, "App_Data") : data, "PrototypeMigration");
            Directory.CreateDirectory(root);
            var completed = Path.Combine(root, "seed-complete");
            if (!string.IsNullOrEmpty(requestUser) && !File.Exists(completed))
            {
                // Discard a session issued against an older, unrelated database.
                System.Web.HttpContext.Current.Response.Cookies.Add(new System.Web.HttpCookie("EventManagementSystem.Auth", "") { Expires = DateTime.Now.AddDays(-1) });
                System.Web.HttpContext.Current.Response.Redirect("/Account/Login", true);
                return;
            }
            using (var db = new ApplicationDbContext())
            {
                db.Database.Initialize(false);
                File.WriteAllText(completed, "Seed complete and schema verified.");
            }
        }
    }
}