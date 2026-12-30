using System.Text;
using CIB.Data;
using CIB.filters;
using CIB.model;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.Extensions.Options;


var builder = WebApplication.CreateBuilder(args);

// تحميل ملف الإعدادات
builder.Configuration.AddJsonFile("appsettings.json", optional: false, reloadOnChange: true);

// إضافة الخدمات
builder.Services.AddControllers(options =>
{
    options.Filters.Add<filteraction>();
}).AddNewtonsoftJson();

// قاعدة البيانات
builder.Services.AddDbContext<dbcontext>(options =>
    options.UseSqlServer("Server=.;Database=CIB;Trusted_Connection=True;Encrypt=True;TrustServerCertificate=True;"));

// Swagger
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// ربط الـ tokenModel1 بقسم jwt في appsettings.json
builder.Services.Configure<tokenModel1>(builder.Configuration.GetSection("jwt"));

// Authentication و Authorization
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        // هيتم قراءة الـ jwt settings بعد Build
        var provider = builder.Services.BuildServiceProvider();
        var jwtSettings = provider.GetRequiredService<IOptions<tokenModel1>>().Value;

        options.SaveToken = true;
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidIssuer = jwtSettings.Issuer,

            ValidateAudience = true,
            ValidAudience = jwtSettings.Aidience,

            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSettings.signkey)),

            ValidateLifetime = true,
            ClockSkew = TimeSpan.Zero
        };
    });

builder.Services.AddAuthorization();

builder.Services.AddSingleton<GmailService>();

var app = builder.Build();

// Middleware
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();
app.Run();
