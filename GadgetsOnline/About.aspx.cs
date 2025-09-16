using System;
using System.Web;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.SystemWebAdapters;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Components;

namespace GadgetsOnline
{
    public partial class About     {
RequestDelegate _next = null;        protected ElementReference MessageLiteral;

        protected void Page_Load(object sender, EventArgs e)
        {
            // In ASP.NET Core, IsPostBack check needs to be implemented differently
            // For now, removing the condition since this is a migration
            {
                // MessageLiteral handling will need to be updated for ASP.NET Core
                // MessageLiteral.Text = "Your application description page.";
            }
        }
        public About(RequestDelegate next)
        {
            _next = next;
        }
    }
}
