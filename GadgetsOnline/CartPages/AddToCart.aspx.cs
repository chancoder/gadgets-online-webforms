using System;
using Microsoft.AspNetCore.SystemWebAdapters;
using GadgetsOnline.Services;
using Microsoft.AspNetCore.Http;
using System.Web;
using System.Threading.Tasks;
using HttpContext = System.Web.HttpContext;


namespace GadgetsOnline.CartPages
{
    public partial class AddToCart
    {
        RequestDelegate _next = null;

        protected void Page_Load(object sender, EventArgs e)
        {
            string idStr = HttpContext.Current.Request.QueryString["id"];
            if (!string.IsNullOrEmpty(idStr) && int.TryParse(idStr, out int id))
            {
                var cart = Services.ShoppingCart.GetCart(HttpContext.Current);
                cart.AddToCart(id);
            }

            // Redirect back to the shopping cart
            HttpContext.Current.Response.Redirect("~/CartPages/ShoppingCart.aspx");
        }

        public AddToCart(RequestDelegate next){}
    }
}
