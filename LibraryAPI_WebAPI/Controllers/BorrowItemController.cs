using Microsoft.AspNetCore.Mvc;

namespace LibraryAPI_WebAPI.Controllers
{
    public class BorrowItemController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
