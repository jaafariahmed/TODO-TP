using Microsoft.AspNetCore.Mvc;

namespace TpTodo.Controllers
{
    public class AuthController : Controller
    {
        public IActionResult Login()
        {
            return View();
        }
        [HttpPost]
        public IActionResult Login(string username, string password)
        {
            if(username == "admin" && password == "1234")
            {
                HttpContext.Session.SetString("IsAuth", "true");
                HttpContext.Session.SetString("username", username);

                return RedirectToAction("Index", "Todos");
            }
            else
            {
                return View();
            }
        }
        public IActionResult Logout()
        {
            HttpContext.Session.Remove("IsAuth");
            HttpContext.Session.Remove("Username");

           return  RedirectToAction("Login");
        }
    }
}
