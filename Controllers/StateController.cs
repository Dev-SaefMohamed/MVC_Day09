using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ApplicationModels;

namespace MVC_G01.Controllers
{
    public class StateController : Controller
    {
        // store data server >> session
        // /State/SetSession?Name=Ali
        public IActionResult SetSession(string Name)
        {
            HttpContext.Session.SetString("name", Name);
            HttpContext.Session.SetInt32("Age", 20);
            return Content("Data Saved!");
        }
        // /State/GetSession
        public IActionResult GetSession()
        {
            string name=HttpContext.Session.GetString("name");
            int? age=HttpContext.Session.GetInt32("Age");
            return Content($"name={name} age={age}");
        }

        // 2- Cookie
        // /state/setcookie
        // Short hand property
        public IActionResult SetCookie()
        {
            CookieOptions options = new CookieOptions();
            options.Expires = DateTime.Now.AddDays(1);

            // seesion Cookie
            HttpContext.Response.Cookies.Append("Name", "ali");
            // Session Persistent
            HttpContext.Response.Cookies.Append("Age", "21", options);
            return Content("Cookie SAved!");
        }
        // /state/getcookie
        public IActionResult GetCookie()
        {
            string Name=HttpContext.Request.Cookies["Name"];
            string Age=HttpContext.Request.Cookies["Age"];
            return Content($"Name is {Name} Age is {Age}");
        }
    }
}
