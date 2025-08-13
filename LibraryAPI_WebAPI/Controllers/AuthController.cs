using LibraryAPI.Application.Repositories.AdminRepos;
using LibraryAPI.Application.Repositories.StudentRepos;
using LibraryAPI_WebAPI.Helpers;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LibraryAPI_WebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly IReadAdminRepo _readAdmin;
        private readonly IReadStudentRepo _readStudent;
        private readonly IConfiguration _config;

        public AuthController(IReadAdminRepo readAdmin, IReadStudentRepo readStudent, IConfiguration config)
        {
            _readAdmin = readAdmin;
            _readStudent = readStudent;
            _config = config;
        }

        public record LoginRequest(string Username, string Password);
        public record TokenResponse(string Token, string Role, string Username);

        [HttpPost("admin/login")]
        public async Task<ActionResult<TokenResponse>> AdminLogin([FromBody] LoginRequest req)
        {
            var admin = await _readAdmin.Table.FirstOrDefaultAsync(a => a.Username == req.Username);
            if (admin is null) return Unauthorized("Kullanıcı bulunamadı.");

            if (admin.Password != req.Password) return Unauthorized("Şifre hatalı.");

            var token = JwtTokenGenerator.GenerateToken(admin.Id.ToString(), admin.Username, "Admin", _config);
            return Ok(new TokenResponse(token, "Admin", admin.Username));
        }

        [HttpPost("student/login")]
        public async Task<ActionResult<TokenResponse>> StudentLogin([FromBody] LoginRequest req)
        {
            var student = await _readStudent.Table.FirstOrDefaultAsync(s => s.Username == req.Username);
            if (student is null) return Unauthorized("Kullanıcı bulunamadı.");

            if (student.Password != req.Password) return Unauthorized("Şifre hatalı.");

            var token = JwtTokenGenerator.GenerateToken(student.Id.ToString(), student.Username, "Student", _config);
            return Ok(new TokenResponse(token, "Student", student.Username));
        }
    }
}

