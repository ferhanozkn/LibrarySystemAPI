using Microsoft.AspNetCore.Mvc;

namespace LibraryAPI_WebAPI.Controllers
{
    public class BookController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
