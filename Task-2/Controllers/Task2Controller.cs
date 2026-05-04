using System.Web.Mvc;

namespace Task_2.Controllers
{
    public class Task2Controller : Controller
    {
        // GET: Task2
        [Authorize]
        public ActionResult Index()
        {
            return View();
        }
    }
}