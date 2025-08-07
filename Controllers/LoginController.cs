using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;
using NextStake.Web.Data;
using System.Linq;

namespace NextStake.Web.Controllers
{
    public class LoginController : Controller
    {
        private readonly ApplicationDbContext _db;

        public LoginController(ApplicationDbContext db)
        {
            _db = db;
        }

        [HttpGet]
        public IActionResult Index()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Authenticate(string username, string password)
        {
            var user = _db.Users.FirstOrDefault(u => u.Username == username && u.Password == password);

            if (user == null)
            {
                ViewBag.Error = "Credenziali non valide";
                return View("Index");
            }

            HttpContext.Session.SetString("Username", user.Username);
            return RedirectToAction("Dashboard", "Home");
        }
    }
}
