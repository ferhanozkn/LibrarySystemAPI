using Microsoft.AspNetCore.Mvc;

namespace LibraryAPI_WebAPI.Controllers
{
    public class CategoryController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
