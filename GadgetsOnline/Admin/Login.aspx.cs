using System;
using GadgetsOnline.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using System.Threading.Tasks;


namespace GadgetsOnline.Admin
{
    public partial class Login : IDisposable
    {
        RequestDelegate _next = null;
        private GadgetsOnline.Services.AuthenticationService authService = new GadgetsOnline.Services.AuthenticationService();
        private readonly IHttpContextAccessor _httpContextAccessor;

        public Login()
        {
            _httpContextAccessor = new HttpContextAccessor();
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            // If user is already authenticated, redirect to admin page
            if (_httpContextAccessor.HttpContext.User.Identity.IsAuthenticated)
            {
                _httpContextAccessor.HttpContext.Response.Redirect("~/Admin/ManageProducts.aspx");
            }
        }

        protected void BtnLogin_Click(object sender, EventArgs e)
        {
            string username = _httpContextAccessor.HttpContext.Request.Form["TxtUsername"].ToString().Trim();
            string password = _httpContextAccessor.HttpContext.Request.Form["TxtPassword"].ToString().Trim();

            if (authService.ValidateUser(username, password))
            {
                // Create authentication ticket
                // Modern authentication approach - will need to be implemented elsewhere
                // ASP.NET Core uses a different authentication model

                // Redirect to requested page or default admin page
                string returnUrl = _httpContextAccessor.HttpContext.Request.Query["ReturnUrl"];
                if (!string.IsNullOrEmpty(returnUrl))
                {
                    _httpContextAccessor.HttpContext.Response.Redirect(returnUrl);
                }
                else
                {
                    _httpContextAccessor.HttpContext.Response.Redirect("~/Admin/ManageProducts.aspx");
                }
            }
            else
            {
                // Display message through ViewData or other mechanism
                _httpContextAccessor.HttpContext.Items["ErrorMessage"] = "Invalid username or password. Please try again.";
                // Cannot directly clear password field in ASP.NET Core
            }
        }

        public void Dispose()
        {
            authService?.Dispose();
        }

        public Login(RequestDelegate next)
        {
            _next = next;
            _httpContextAccessor = new HttpContextAccessor();
        }
    }
}
