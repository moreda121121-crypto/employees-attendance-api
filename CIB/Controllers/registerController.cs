using Microsoft.AspNetCore.Mvc;
using CIB.Data;
using CIB.model;
using Microsoft.EntityFrameworkCore;
using SiteLib.Bcy.Net;

namespace CIB.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RegisterController : ControllerBase
    {
        private readonly dbcontext dbcontext;
        private readonly GmailService gmailService;

        public RegisterController(dbcontext dbcontext, GmailService gmailService)
        {
            this.dbcontext = dbcontext;
            this.gmailService = gmailService;
        }

        // POST: api/Register/register
        [HttpPost("register")]
        public async Task<IActionResult> AddUser([FromForm] RegisterDto register)
        {
            // تحقق من وجود البريد الإلكتروني في قاعدة البيانات
            if (await dbcontext.Set<users>().AnyAsync(u => u.Email == register.Email))
                return BadRequest("Email already exists");

            // إنشاء OTP
            var otp = new Random().Next(100000, 999999).ToString();

            // إرسال OTP عبر البريد الإلكتروني
            var emailSent = await gmailService.SendOtpAsync(register.Email, otp);
            if (!emailSent)
            {
                return BadRequest("Failed to send OTP. Please try again later.");
            }

            // تخزين OTP في قاعدة البيانات مع تاريخ الإنشاء
            var otpRecord = new OtpEntry
            {
                Email = register.Email,
                Code = otp,
                CreatedAt = DateTime.UtcNow
            };

            await dbcontext.Set<OtpEntry>().AddAsync(otpRecord);
            await dbcontext.SaveChangesAsync();

            return Ok(new { message = "User registered. OTP sent to email." });
        }

        // تحقق من OTP
        [HttpPost("verify-otp")]
        public async Task<IActionResult> VerifyOtp([FromForm] VerifyOtpDto verifyOtpDto)
        {
            // تحقق من وجود الـ OTP في قاعدة البيانات
            var otpRecord = await dbcontext.Set<OtpEntry>()
                                            .Where(o => o.Email == verifyOtpDto.Email)
                                            .OrderByDescending(o => o.CreatedAt)
                                            .FirstOrDefaultAsync();

            if (otpRecord == null)
                return BadRequest("OTP not found for this email.");

            // تحقق من صلاحية الـ OTP
            if (otpRecord.Code != verifyOtpDto.Otp)
                return BadRequest("Invalid OTP.");

            // تحقق من انتهاء صلاحية الـ OTP
            if (DateTime.UtcNow > otpRecord.CreatedAt.AddMinutes(10))
                return BadRequest("OTP expired.");

            return Ok(new { message = "OTP verified successfully." });
        }
    }

    // DTO لتحقق من OTP
    public class VerifyOtpDto
    {
        public string Email { get; set; }
        public string Otp { get; set; }
    }

    // DTO لتسجيل المستخدم
    public class RegisterDto
    {
        public string Email { get; set; }
        public string Name { get; set; }
        public string Phone { get; set; }
        public string password { get; set; }
        public string Description { get; set; }
        public string Role { get; set; }
    }
}
