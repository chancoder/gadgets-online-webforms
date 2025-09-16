using System;
using Microsoft.AspNetCore.Http;
using System.Threading.Tasks;
using Microsoft.AspNetCore.SystemWebAdapters;
using Microsoft.AspNetCore.Http.Extensions;
using System.Dynamic;


namespace GadgetsOnline.Store
{
    public partial class Details     {
        private RequestDelegate _next = null;
        private Services.Inventory inventory;
        private IHttpContextAccessor _httpContextAccessor;
        protected dynamic CategoryRepeater;
        protected dynamic ProductName;
        protected dynamic ProductImage;
        protected dynamic CategoryName;
        protected dynamic CategoryDescription;
        protected dynamic ProductPrice;
        protected dynamic AddToCartLink;

        public HttpContext HttpContext => _httpContextAccessor?.HttpContext;

        protected void Page_Load(object sender, EventArgs e)
        {
            // In ASP.NET Core, always load data since page state isn't maintained between requests
            LoadCategories();
            LoadProductDetails();
        }

        private void LoadCategories()
        {
            inventory = new Services.Inventory();
            var categories = inventory.GetAllCategories();
            CategoryRepeater.DataSource = categories;
            CategoryRepeater.DataBind();
        }

        private void LoadProductDetails()
        {
            string idStr = HttpContext.Request.Query["id"].ToString();
            if (string.IsNullOrEmpty(idStr) || !int.TryParse(idStr, out int id))
            {
                HttpContext.Response.Redirect("~/");
                return;
            }

            inventory = new Services.Inventory();
            var product = inventory.GetProductById(id);
            if (product == null)
            {
                HttpContext.Response.Redirect("~/");
                return;
            }

            ProductName.Text = product.Name;
            ProductImage.ImageUrl = ResolveApplicationUrl(product.ProductArtUrl);
            ProductImage.AlternateText = product.Name;
            CategoryName.Text = product.Category.Name;
            CategoryDescription.Text = product.Category.Description;
            ProductPrice.Text = string.Format("{0:F}", product.Price);
            AddToCartLink.NavigateUrl = ResolveApplicationUrl($"~/CartPages/AddToCart.aspx?id={product.ProductId}");
        }

        public Details(RequestDelegate next, IHttpContextAccessor httpContextAccessor)
        {
            _next = next;
            _httpContextAccessor = httpContextAccessor;
        }

        private string ResolveApplicationUrl(string url)
        {
            if (string.IsNullOrEmpty(url))
                return url;

            if (url.StartsWith("~/"))
            {
                var request = HttpContext.Request;
                var basePath = request.PathBase.Value;
                return basePath + url.Substring(1);
            }

            return url;
        }
    }
}
