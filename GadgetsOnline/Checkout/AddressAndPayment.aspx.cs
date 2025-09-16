using System;
using System.Text.RegularExpressions;
using Microsoft.AspNetCore.Http;
using GadgetsOnline.Models;
using GadgetsOnline.Services;

using System.Threading.Tasks;


namespace GadgetsOnline.Checkout
{
    public partial class AddressAndPayment     {
RequestDelegate _next = null;        private Services.Inventory inventory;
        // ASP.NET Core doesn't use WebControls, these will be replaced with form fields
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Address { get; set; }
        public string City { get; set; }
        public string State { get; set; }
        public string PostalCode { get; set; }
        public string Country { get; set; }
        public string Phone { get; set; }
        public string Email { get; set; }
        public string ErrorMessage { get; set; }

        private OrderProcessing orderProcessing;
        private OrderProcessing GetOrderProcess()
        {
            if (this.orderProcessing == null)
            {
                this.orderProcessing = new OrderProcessing();
            }
            return this.orderProcessing;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            // Load categories logic will be handled differently in ASP.NET Core
            inventory = new Services.Inventory();
            var categories = inventory.GetAllCategories();
            // Here we would set the categories to be used in the view

            await _next(context);
        }

        private bool ValidateForm()
        {
            if (string.IsNullOrWhiteSpace(FirstName))
            {
                ErrorMessage = "First Name is required.";
                return false;
            }
            if (string.IsNullOrWhiteSpace(LastName))
            {
                ErrorMessage = "Last Name is required.";
                return false;
            }
            if (string.IsNullOrWhiteSpace(Address))
            {
                ErrorMessage = "Address is required.";
                return false;
            }
            if (string.IsNullOrWhiteSpace(City))
            {
                ErrorMessage = "City is required.";
                return false;
            }
            if (string.IsNullOrWhiteSpace(State))
            {
                ErrorMessage = "State is required.";
                return false;
            }
            if (string.IsNullOrWhiteSpace(PostalCode))
            {
                ErrorMessage = "Postal Code is required.";
                return false;
            }
            if (string.IsNullOrWhiteSpace(Country))
            {
                ErrorMessage = "Country is required.";
                return false;
            }
            if (string.IsNullOrWhiteSpace(Phone))
            {
                ErrorMessage = "Phone is required.";
                return false;
            }
            if (string.IsNullOrWhiteSpace(Email))
            {
                ErrorMessage = "Email is required.";
                return false;
            }

            // Validate email format
            string emailPattern = @"^[A-Za-z0-9._%+-]+@[A-Za-z0-9.-]+\.[A-Za-z]{2,4}$";
            if (!Regex.IsMatch(Email, emailPattern))
            {
                ErrorMessage = "Email is not valid.";
                return false;
            }

            return true;
        }

        public async Task ProcessOrder(HttpContext context)
        {
            if (ValidateForm())
            {
                try
                {
                    var order = new Order
                    {
                        FirstName = FirstName?.Trim(),
                        LastName = LastName?.Trim(),
                        Address = Address?.Trim(),
                        City = City?.Trim(),
                        State = State?.Trim(),
                        PostalCode = PostalCode?.Trim(),
                        Country = Country?.Trim(),
                        Phone = Phone?.Trim(),
                        Email = Email?.Trim(),
                        Username = "Anonymous",
                        OrderDate = DateTime.Now
                    };

                    bool result = GetOrderProcess().ProcessOrder(order, context);
                    context.Response.Redirect($"/Checkout/Complete?id={order.OrderId}");
                }
                catch (Exception ex)
                {
                    ErrorMessage = "An error occurred while processing your order. Please try again.";
                }
            }
        }
        public AddressAndPayment(RequestDelegate next)
        {
            _next = next;
        }
    }
}
