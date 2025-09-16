using System;
using Microsoft.AspNetCore.Http;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using System.Collections;

namespace GadgetsOnline.Store
{
    public class Repeater
    {
        public object DataSource { get; set; }
        public void DataBind() { /* Implementation */ }
    }
    public class Literal
    {
        public string Text { get; set; }
    }
    public partial class Browse
    {
        private RequestDelegate _next = null;
        private Services.Inventory inventory;
        protected Repeater ProductRepeater;
        protected Repeater CategoryRepeater;
        protected Literal CategoryTitle;

        protected void Page_Load(HttpContext httpContext, EventArgs e)
        {
            if (httpContext.Request.Method != "POST")
            {
                LoadCategories();
                LoadProductsByCategory(httpContext);
            }
        }

        private void LoadCategories()
        {
            inventory = new Services.Inventory();
            var categories = inventory.GetAllCategories();
            CategoryRepeater.DataSource = categories;
            CategoryRepeater.DataBind();
        }

        private void LoadProductsByCategory(HttpContext httpContext)
        {
            string category = httpContext.Request.Query["Category"];
            if (string.IsNullOrEmpty(category))
            {
                httpContext.Response.Redirect("~/");
                return;
            }

            inventory = new Services.Inventory();
            var products = inventory.GetAllProductsInCategory(category);
            ProductRepeater.DataSource = products;
            ProductRepeater.DataBind();
            CategoryTitle.Text = category;
        }

        public Browse(RequestDelegate next)
        {
            _next = next;
        }
    }
}
