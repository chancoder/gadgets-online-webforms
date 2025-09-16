using System;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Http.Extensions;

namespace GadgetsOnline.Admin
{
    public partial class Logout     {
RequestDelegate _next = null;        protected void Page_Load(object sender, EventArgs e)
        {
// Sign out the user - using .NET Core authentication
            // We don't have direct access to SignOutAsync

            // Clear the session
            HttpContext?.Session?.Clear();
            // Session.Abandon() has no equivalent in ASP.NET Core

            // Clear any authentication cookies
            const string cookieName = ".AspNetCore.Cookies"; // Default cookie name for ASP.NET Core auth
            if (HttpContext?.Request?.Cookies[cookieName] != null)
            {
                var cookieOptions = new CookieOptions();
                cookieOptions.Expires = DateTime.Now.AddYears(-1);
                cookieOptions.Path = "/";
                HttpContext?.Response?.Cookies.Append(cookieName, "", cookieOptions);
            }
        }
public Logout(RequestDelegate next){ _next = next; }

        // Property to access HttpContext
        private HttpContext HttpContext => new HttpContextAccessor().HttpContext;
    }
}
