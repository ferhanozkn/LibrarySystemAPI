using Microsoft.AspNetCore.Mvc;

namespace LibraryAPI_WebAPI.Controllers
{
    public class BorrowRecordController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
