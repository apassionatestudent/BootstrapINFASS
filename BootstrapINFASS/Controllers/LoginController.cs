using Microsoft.AspNetCore.Mvc;

namespace BootstrapINFASS.Controllers
{
    public class LoginController : Controller
    {
        // GET: /Login
        [HttpGet]
        [Route("/Login")]
        public IActionResult Login()
        {
            return View();
        }
    }
}