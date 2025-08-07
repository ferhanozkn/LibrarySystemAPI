using LibraryAPI.Application.Abstractions;
using Microsoft.AspNetCore.Mvc;

namespace LibraryAPI_WebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AdminController : Controller
    {
        private readonly IAdminService _adminService;
        public AdminController(IAdminService adminService)
        {
            _adminService = adminService;
        }

        [HttpGet("GetAllAdmins")]
        public async Task<IActionResult> GetAllAdmins()
        {
            var admins = await _adminService.GetAllAdminsSync();
            return Ok(admins);
        }
    }
}
