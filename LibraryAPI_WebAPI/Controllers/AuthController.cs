using LibraryAPI.Application.Repositories.AdminRepos;
using LibraryAPI.Application.Repositories.StudentRepos;
using LibraryAPI.Domain.Entities;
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
        private readonly IWriteAdminRepo _writeAdmin;
        private readonly IWriteStudentRepo _writeStudent;
        private readonly IConfiguration _config;

        public AuthController(IReadAdminRepo readAdmin, IReadStudentRepo readStudent, IConfiguration config,
            IWriteAdminRepo writeAdmin, IWriteStudentRepo writeStudent)
        {
            _readAdmin = readAdmin;
            _readStudent = readStudent;
            _config = config;
            _writeAdmin = writeAdmin;
            _writeStudent = writeStudent;
        }

        public record LoginRequest(string Username, string Password);
        public record TokenResponse(string Token, string RefreshToken, string Role, string Username);

        [HttpPost("admin/login")]
        public async Task<ActionResult<TokenResponse>> AdminLogin([FromBody] LoginRequest req)
        {
            var admin = await _readAdmin.Table.FirstOrDefaultAsync(a => a.Username == req.Username);
            if (admin is null) return Unauthorized("Kullanıcı bulunamadı.");

            if (admin.Password != req.Password) return Unauthorized("Şifre hatalı.");

            var token = JwtTokenGenerator.GenerateToken(admin.Id.ToString(), admin.Username, "Admin", _config);
            admin.CurrentToken = token;
            admin.CurrentTokenCreatedAt = DateTime.UtcNow;
            var expiresInMinutes = _config.GetValue<double>("Jwt:ExpiresInMinutes");
            admin.CurrentTokenExpiresAt = DateTime.UtcNow.AddMinutes(expiresInMinutes);

            var refresh = RefreshTokenHelper.GenerateRefreshToken();
            admin.RefreshToken = refresh;
            admin.RefreshTokenCreatedAt = DateTime.UtcNow;
            var expiresInDays = _config.GetValue<double>("Jwt:RefreshTokenExpiresInDays");
            admin.RefreshTokenExpiresAt = DateTime.UtcNow.AddDays(expiresInDays);

            await _writeAdmin.UpdateAsync(admin);

            return Ok(new TokenResponse(token, refresh, "Admin", admin.Username));
        }

        [HttpPost("student/login")]
        public async Task<ActionResult<TokenResponse>> StudentLogin([FromBody] LoginRequest req)
        {
            var student = await _readStudent.Table.FirstOrDefaultAsync(a => a.Username == req.Username);
            if (student is null) return Unauthorized("Kullanıcı bulunamadı.");

            if (student.Password != req.Password) return Unauthorized("Şifre hatalı.");

            var token = JwtTokenGenerator.GenerateToken(student.Id.ToString(), student.Username, "Student", _config);
            student.CurrentToken = token;
            student.CurrentTokenCreatedAt = DateTime.UtcNow;
            var expiresInMinutes = _config.GetValue<double>("Jwt:ExpiresInMinutes");
            student.CurrentTokenExpiresAt = DateTime.UtcNow.AddMinutes(expiresInMinutes);

            var refresh = RefreshTokenHelper.GenerateRefreshToken();
            student.RefreshToken = refresh;
            student.RefreshTokenCreatedAt = DateTime.UtcNow;
            var expiresInDays = _config.GetValue<double>("Jwt:RefreshTokenExpiresInDays");
            student.RefreshTokenExpiresAt =DateTime.UtcNow.AddDays(expiresInDays);

            await _writeStudent.UpdateAsync(student);

            return Ok(new TokenResponse(token, refresh, "Student", student.Username));
        }

        public record RefreshRequest(string Username, string RefreshToken);
        public record RefreshResponse(string Token, string RefreshToken);

        [HttpPost("refresh")]
        public async Task<ActionResult<RefreshResponse>> Refresh([FromBody] RefreshRequest req)
        {
            // önce admin
            var admin = await _readAdmin.Table.FirstOrDefaultAsync(a => a.Username == req.Username);
            if (admin is not null)
            {
                var result = await HandleRefreshForAdmin(admin, req.RefreshToken);
                if (result is not null) return Ok(result);
            }

            // sonra student
            var student = await _readStudent.Table.FirstOrDefaultAsync(s => s.Username == req.Username);
            if (student is not null)
            {
                var result = await HandleRefreshForStudent(student, req.RefreshToken);
                if (result is not null) return Ok(result);
            }

            return Unauthorized("Geçersiz veya süresi dolmuş refresh token.");
        }

        private async Task<RefreshResponse?> HandleRefreshForAdmin(dynamic admin, string incomingRefresh)
        {
            if (!IsRefreshValid(admin, incomingRefresh)) return null;

            // rotation
            var newRefresh = RefreshTokenHelper.GenerateRefreshToken();
            admin.RefreshTokenReplacedBy = newRefresh;
            admin.RefreshTokenRevokedAt = DateTime.UtcNow;

            admin.RefreshToken = newRefresh;
            admin.RefreshTokenCreatedAt = DateTime.UtcNow;
            var expiresInDays = _config.GetValue<double>("Jwt:RefreshTokenExpiresInDays");
            admin.RefreshTokenExpiresAt = DateTime.UtcNow.AddDays(expiresInDays);

            var access = JwtTokenGenerator.GenerateToken(admin.Id.ToString(), admin.Username, "Admin", _config);

            await _writeAdmin.UpdateAsync(admin);
            await _writeAdmin.SaveChangesAsync();

            return new RefreshResponse(access, newRefresh);
        }

        private async Task<RefreshResponse?> HandleRefreshForStudent(dynamic student, string incomingRefresh)
        {
            if (!IsRefreshValid(student, incomingRefresh)) return null;

            var newRefresh = RefreshTokenHelper.GenerateRefreshToken();
            student.RefreshTokenReplacedBy = newRefresh;
            student.RefreshTokenRevokedAt = DateTime.UtcNow;

            student.RefreshToken = newRefresh;
            student.RefreshTokenCreatedAt = DateTime.UtcNow;
            var expiresInDays = _config.GetValue<double>("Jwt:RefreshTokenExpiresInDays");
            student.RefreshTokenExpiresAt = DateTime.UtcNow.AddDays(expiresInDays);

            var access = JwtTokenGenerator.GenerateToken(student.Id.ToString(), student.Username, "Student", _config);

            await _writeStudent.UpdateAsync(student);
            await _writeStudent.SaveChangesAsync();

            return new RefreshResponse(access, newRefresh);
        }


        private static bool IsRefreshValid(dynamic user, string incomingRefresh)
        {
            if (user.RefreshToken is null) return false;
            if (user.RefreshToken != incomingRefresh) return false;
            if (user.RefreshTokenExpiresAt is null || user.RefreshTokenExpiresAt <= DateTime.UtcNow) return false;
            return true;
        }

    }
}

