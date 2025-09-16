using System;
using GadgetsOnline.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;


namespace GadgetsOnline.Checkout
{
    public partial class Complete
    {
        private RequestDelegate _next = null;
        private Services.Inventory inventory;

        // Using regular properties instead of WebForms controls
        public object CategoryRepeater { get; set; }
        public string OrderId { get; set; }

        public Complete(RequestDelegate next)
        {
            _next = next;
        }

        protected void Page_Load(HttpContext httpContext, EventArgs e)
        {
            if (httpContext.Request.Method != "POST")
            {
                LoadCategories();
                LoadOrderId(httpContext);
            }
        }

        private void LoadCategories()
        {
            inventory = new Services.Inventory();
            var categories = inventory.GetAllCategories();
            CategoryRepeater = categories;
        }

        private void LoadOrderId(HttpContext httpContext)
        {
            string idStr = httpContext.Request.Query["id"];
            if (!string.IsNullOrEmpty(idStr) && int.TryParse(idStr, out int id))
            {
                OrderId = id.ToString();
            }
        }
    }
}
