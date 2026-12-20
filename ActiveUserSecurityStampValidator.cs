using System;
using System.Threading.Tasks;
using Microsoft.AspNet.Identity;
using Microsoft.Owin.Security;
using EventManagementSystemProject.Models;

namespace EventManagementSystemProject
{
    public static class ActiveAccount
    {
        public static async Task<System.Security.Claims.ClaimsIdentity> ValidateAsync(
            ApplicationUserManager manager,
            ApplicationUser user, TimeSpan interval)
        {
            if (user == null || !user.IsActive) return null;
            return await manager.CreateIdentityAsync(user, DefaultAuthenticationTypes.ApplicationCookie);
        }
    }
}

