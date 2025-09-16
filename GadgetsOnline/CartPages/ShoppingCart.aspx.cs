using System;
using Microsoft.AspNetCore.Http;
using GadgetsOnline.Services;
using System.Threading.Tasks;
using System.Web;
using Microsoft.AspNetCore.Http.Extensions;
using HttpContext = Microsoft.AspNetCore.Http.HttpContext;
using System.Net;
using System.Collections.Generic;


namespace GadgetsOnline.CartPages
{
    public partial class ShoppingCartPage     {
        RequestDelegate _next = null;
        private HttpContext _httpContext;
        private Services.Inventory inventory;

        // Properties to replace WebForms controls
        public IEnumerable<object> Categories { get; set; }
        public IEnumerable<object> CartItems { get; set; }
        public string CartTotal { get; set; }
        public string UpdateMessageText { get; set; }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (_httpContext.Request.Method != "POST")
            {
                LoadCategories();
                LoadCart();
            }
        }

        private void LoadCategories()
        {
            inventory = new Services.Inventory();
            var categories = inventory.GetAllCategories();
            Categories = categories;
            // No need for DataBind() in ASP.NET Core
        }

        private void LoadCart()
        {
            var cart = Services.ShoppingCart.GetCart(_httpContext);
            CartItems = cart.GetCartItems();
            CartTotal = cart.GetTotal().ToString("C");
        }

protected void CartGrid_RowCommand(object sender, EventArgs e)
{
    var commandEventArgs = e as dynamic;
    if (commandEventArgs != null && commandEventArgs.CommandName == "Remove")
    {
        int productId = Convert.ToInt32(commandEventArgs.CommandArgument);
        var cart = Services.ShoppingCart.GetCart(_httpContext);
                int itemCount = cart.RemoveFromCart(productId);

                inventory = new Services.Inventory();
                string productName = inventory.GetProductNameById(productId);

                UpdateMessageText = WebUtility.HtmlEncode(productName) + " has been removed from your shopping cart.";

                // Refresh the cart
                LoadCart();
            }
        }

        public ShoppingCartPage(RequestDelegate next, IHttpContextAccessor httpContextAccessor)
        {
            _next = next;
            _httpContext = httpContextAccessor.HttpContext;
        }
    }
}
