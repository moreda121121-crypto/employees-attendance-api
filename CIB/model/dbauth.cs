using System.Text;
using System.Text.Encodings.Web;
using CIB.Data;
using Microsoft.AspNetCore.Authentication;
using Microsoft.Extensions.Options;
using System.Security.Claims;
using CIB.model;

namespace CIB.Auth
{
    public class BasicAuthenticationHandler : AuthenticationHandler<AuthenticationSchemeOptions>
    {
        private readonly dbcontext _dbcontext; // ده علشان أقدر أكلم قاعدة البيانات وأسألها على الموظفين

        public BasicAuthenticationHandler(
            IOptionsMonitor<AuthenticationSchemeOptions> options, // إعدادات السيستم
            ILoggerFactory logger, // لوجات
            UrlEncoder encoder, // بيساعد في الترميز
            dbcontext dbcontext) // قاعدة البيانات اللي بنشتغل عليها
            : base(options, logger, encoder)
        {
            _dbcontext = dbcontext; // بخزن الـ dbcontext عشان أستخدمه بعدين
        }

        protected override Task<AuthenticateResult> HandleAuthenticateAsync()
        {
            // أول حاجة أتأكد إن فيه Authorization Header موجود في الريكوست
            if (!Request.Headers.ContainsKey("Authorization"))
                return Task.FromResult(AuthenticateResult.Fail("Missing Authorization Header"));

            string decodedCredentials;
            try
            {
                // بجيب الهيدر نفسه
                var authHeader = Request.Headers["Authorization"].ToString();

                // أتأكد إنه من نوع Basic
                if (!authHeader.StartsWith("Basic", StringComparison.OrdinalIgnoreCase))
                    return Task.FromResult(AuthenticateResult.Fail("Invalid Authorization Header"));

                // بشيل كلمة Basic من الأول و بسيب الباقي اللي هو Base64
                var base64 = authHeader["Basic".Length..].Trim();

                // بفك تشفير الـ Base64 وأحوله لـ سترينج عادي
                decodedCredentials = Encoding.UTF8.GetString(Convert.FromBase64String(base64));
            }
            catch
            {
                // لو فيه مشكلة في فك التشفير، يبقى هيرجع رفض
                return Task.FromResult(AuthenticateResult.Fail("Invalid Authorization Encoding"));
            }

            // بقسم الـ سترينج ده لـ يوزر وباسورد بالشكل ده "username:password"
            var parts = decodedCredentials.Split(':', 2);

            // لو مpasswordقسموش صح (يعني مفيش :) يبقى فشل
            if (parts.Length != 2)
                return Task.FromResult(AuthenticateResult.Fail("Invalid Authorization Format"));

            var username = parts[0]; // اسم المستخدم
            var password = parts[1]; // الباسورد

            // بروح قاعدة البيانات وأدور على موظف عنده نفس الاسم والباسورد
            var employee = _dbcontext.Set<Employee>().FirstOrDefault(e => e.name == username && e.Password == password);

            // لو ملقتش الموظف ده، يبقى فشل
            if (employee == null)
                return Task.FromResult(AuthenticateResult.Fail("Invalid Username or Password"));

            // دلوقتي أتأكد إن الرول بتاعه يا HR يا ADMIN
            if (employee.Role != "HR" && employee.Role != "ADMIN")
                return Task.FromResult(AuthenticateResult.Fail("Unauthorized Role"));

            var identity = new ClaimsIdentity(new Claim[]

            {

                new Claim(ClaimTypes.NameIdentifier, employee.id.ToString()), // رقم تعريف فريد
                new Claim(ClaimTypes.Name, employee.name), // اسم الموظف
                new Claim(ClaimTypes.Role, employee.Role) // الدور بتاعه (HR أو ADMIN)
            }, "Basic");

            var principal = new ClaimsPrincipal(identity);
            var ticket = new AuthenticationTicket(principal, "Basic");

            return Task.FromResult(AuthenticateResult.Success(ticket));
            // return Task.FromResult(AuthenticateResult.Fail("Invalid Username or Password"));
        }


    }
}
