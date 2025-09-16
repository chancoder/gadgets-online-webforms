using System;
using Microsoft.AspNetCore.Http;
using System.Threading.Tasks;
using System.Security.Claims;

namespace GadgetsOnline.Admin
{
    public partial class ManageProducts
    {
        RequestDelegate _next = null;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public string WelcomeMessage { get; private set; }

        public ManageProducts(RequestDelegate next, IHttpContextAccessor httpContextAccessor = null)
        {
            _next = next;
            _httpContextAccessor = httpContextAccessor;
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (_httpContextAccessor?.HttpContext?.Request?.Method != "POST")
            {
                // Set welcome message with current user
                if (_httpContextAccessor?.HttpContext?.User?.Identity?.IsAuthenticated == true)
                {
                    WelcomeMessage = $"Welcome, {_httpContextAccessor.HttpContext.User.Identity.Name}";
                }

                // Title can't be set via Page property in .NET Core
                // This would need to be handled differently in ASP.NET Core
            }
        }
    }
}
