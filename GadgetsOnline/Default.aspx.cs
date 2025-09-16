using System;
using System.Collections.Generic;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

using System.Threading.Tasks;


namespace GadgetsOnline
{
    public partial class Default
    {
        private RequestDelegate _next = null;
        private Services.Inventory inventory;
        protected IEnumerable<dynamic> ProductRepeater { get; set; }
        protected IEnumerable<dynamic> CategoryRepeater { get; set; }
        protected HttpContext HttpContext { get; set; }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (HttpContext != null && HttpContext.Request.Method != "POST")
            {
                LoadBestSellers();
                LoadCategories();
            }
        }

        private void LoadBestSellers()
        {
            inventory = new Services.Inventory();
            ProductRepeater = inventory.GetBestSellers(6);
        }

        private void LoadCategories()
        {
            inventory = new Services.Inventory();
            CategoryRepeater = inventory.GetAllCategories();
        }

        public Default(RequestDelegate next)
        {
            _next = next;
        }
    }
}
