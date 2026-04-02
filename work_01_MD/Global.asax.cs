using Microsoft.AspNet.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Web.Optimization;
using System.Web.Routing;

namespace work_01_MD
{
    public class MvcApplication : System.Web.HttpApplication
    {
        protected void Application_Start()
        {
            AreaRegistration.RegisterAllAreas();
            FilterConfig.RegisterGlobalFilters(GlobalFilters.Filters);
            RouteConfig.RegisterRoutes(RouteTable.Routes);
            BundleConfig.RegisterBundles(BundleTable.Bundles);
        }
        private void CreateRolesAndUsers()
        {
            var context = new work_01_MD.Models.ApplicationDbContext();
            var roleManager = new Microsoft.AspNet.Identity.RoleManager<Microsoft.AspNet.Identity.EntityFramework.IdentityRole>(new Microsoft.AspNet.Identity.EntityFramework.RoleStore<Microsoft.AspNet.Identity.EntityFramework.IdentityRole>(context));
            var userManager = new Microsoft.AspNet.Identity.UserManager<work_01_MD.Models.ApplicationUser>(new Microsoft.AspNet.Identity.EntityFramework.UserStore<work_01_MD.Models.ApplicationUser>(context));

            if (!roleManager.RoleExists("Admin"))
            {
                roleManager.Create(new Microsoft.AspNet.Identity.EntityFramework.IdentityRole("Admin"));
            }
            if (!roleManager.RoleExists("User"))
            {
                roleManager.Create(new Microsoft.AspNet.Identity.EntityFramework.IdentityRole("User"));
            }

            var user = new work_01_MD.Models.ApplicationUser();

            user.UserName = "Shabiha70@gmail.com";
            user.Email = "Shabiha70@gmail.com";

            userManager.PasswordValidator = new Microsoft.AspNet.Identity.PasswordValidator
            {
                RequiredLength = 1,
                RequireNonLetterOrDigit = false,
                RequireDigit = false,
                RequireLowercase = false,
                RequireUppercase = false,
            };

            userManager.UserValidator = new Microsoft.AspNet.Identity.UserValidator<work_01_MD.Models.ApplicationUser>(userManager)
            {
                AllowOnlyAlphanumericUserNames = false,
                RequireUniqueEmail = false
            };

            var check = userManager.Create(user, "admin");

            if (check.Succeeded)
            {
                userManager.AddToRole(user.Id, "Admin");
            }
        }
    }
}
