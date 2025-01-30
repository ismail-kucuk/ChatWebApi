using Microsoft.EntityFrameworkCore;
using MyWebApiProject.Data;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using ChatWebApi.Controllers.Spotify;

var builder = WebApplication.CreateBuilder(args);

// JWT ayarlarını al
var jwtSettings = builder.Configuration.GetSection("JwtSettings");
var secretKey = Encoding.UTF8.GetBytes(jwtSettings.GetValue<string>("Secret") ?? throw new InvalidOperationException("Secret key is missing"));

// Veritabanı servisini ekle
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"))
);

// CORS politikası
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAllOrigins", builder =>
        builder.AllowAnyOrigin()
               .AllowAnyMethod()
               .AllowAnyHeader());
});

// Authentication (JWT)
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = jwtSettings.GetValue<string>("Issuer"),
            ValidAudience = jwtSettings.GetValue<string>("Audience"),
            IssuerSigningKey = new SymmetricSecurityKey(secretKey)
        };
    });

// Session yönetimi
builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(30);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});

// SignalR servisini ekle
builder.Services.AddSignalR();

// API Controller'ları ekle
builder.Services.AddControllers();
builder.Services.AddScoped<SpotifyController>();

var app = builder.Build();

app.UseRouting(); // Önce yönlendirmeyi aktif et

app.UseCors("AllowAllOrigins");

app.UseAuthentication(); // Kimlik doğrulamayı önce yap
app.UseAuthorization();  // Yetkilendirme burada olmalı

app.UseSession();
app.UseStaticFiles(); // Statik dosyaları sunma

// SignalR ve API endpoint'leri
app.MapHub<ChatHub>("/chatHub");
app.MapControllers();

app.Run();