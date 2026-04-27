using Practical_15.Models.Entities;
using Practical_15.Models.Interfaces;
using Practical_15.Models.Services;
using System.Web.Mvc;
using System.Web.Security;

namespace Practical_15.Controllers
{
    public class AuthController : Controller
    {
        private readonly IUserRepository repo = new UserRepository();
        // GET: Auth
        [Authorize]
        public ActionResult Index()
        {
            return View();
        }

        public ActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public ActionResult Login(string username, string password)
        {
            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                ViewBag.Error = "All fields are required";
                return View();
            }

            var user = repo.GetUser(username, password);

            if (user != null)
            {
                FormsAuthentication.SetAuthCookie(username, false);
                return RedirectToAction("Index", "Home");
            }

            ViewBag.Error = "Invalid Username or Password";
            return View();
        }

        public ActionResult Signup()
        {
            return View();
        }

        [HttpPost]
        public ActionResult Signup(User u)
        {
            if (string.IsNullOrEmpty(u.Username) || string.IsNullOrEmpty(u.Password))
            {
                ViewBag.Error = "All fields are required";
                return View(u);
            }

            repo.AddUser(u);

            return RedirectToAction("Login");
        }
        public ActionResult Logout()
        {
            FormsAuthentication.SignOut();
            return RedirectToAction("Login");
        }
    }
}