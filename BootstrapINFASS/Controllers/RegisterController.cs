using BootstrapINFASS.Models;
using Microsoft.AspNetCore.Mvc;

namespace BootstrapINFASS.Controllers
{
    public class RegisterController : Controller
    {
        // GET: /Register
        [HttpGet]
        [Route("/Register")]
        public IActionResult Register()
        {
            return View();
        }

        // POST: /Register
        // Matches the whiteboard signature: Register(string n, string a, string u, string p)
        // No database - we just build the object in memory and hand it back.
        [HttpPost]
        [Route("/Register")]
        public IActionResult Register(string n, string email, string gender, int? age, string a, string u, string p)
        {
            if (string.IsNullOrWhiteSpace(n) || string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(u) || string.IsNullOrWhiteSpace(p))
            {
                return Json(new { success = false, message = "Name, email, username and password are required." });
            }

            var newUser = new RegisterModel(n, email, gender, age, a, u, p);

            // No DB call here - newUser just lives for this request.
            // BuildInsertQuery() only formats the values as text; nothing is executed.
            string query = newUser.BuildInsertQuery();

            return Json(new { success = true, message = $"Registered {newUser.Name} successfully!", query = query });
        }
    }
}
