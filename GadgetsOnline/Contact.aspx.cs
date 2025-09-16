using System;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.SystemWebAdapters;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;


namespace GadgetsOnline
{
    public partial class Contact : Controller
    {
        RequestDelegate _next = null;
        protected string MessageLiteral;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (Request.Method != "POST")
            {
                MessageLiteral = "Your contact page.";
            }
        }

        public Contact(RequestDelegate next)
        {
            _next = next;
        }
    }
}
