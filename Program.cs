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
var secretKey = Encoding.UTF8.GetBytes(jwtSettings["Secret"]);

// Veritabanı servisini ekle
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"))
);
builder.Services.AddCors(options =>
{
   options.AddPolicy("AllowAllOrigins", builder =>
       builder.AllowAnyOrigin()  // Tüm origin'lere izin verir
              .AllowAnyMethod()  // Tüm HTTP metodlarına izin verir
              .AllowAnyHeader()); // Tüm başlıklara izin verir
});



// Add Authentication
builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
}).AddJwtBearer(options =>
{
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = true,
        ValidateAudience = true,
        ValidateLifetime = true,
        ValidateIssuerSigningKey = true,
        ValidIssuer = builder.Configuration["Jwt:Issuer"],
        ValidAudience = builder.Configuration["Jwt:Audience"],
        IssuerSigningKey = new SymmetricSecurityKey(secretKey) // Secret key'i buraya ekliyoruz
    };
});
builder.Services.AddDistributedMemoryCache(); // Session için in-memory cache
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(30); // Session timeout süresi
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});

// SignalR servisini ekle
builder.Services.AddSignalR();

// API Controller'ları ekle
builder.Services.AddControllers();
builder.Services.AddScoped<SpotifyController>();

var app = builder.Build();
app.UseCors("AllowAllOrigins");

// Authentication ve Authorization kullan
app.UseAuthentication();
app.UseAuthorization();
app.UseSession();
// Route'ları kullan
app.UseRouting();
app.UseStaticFiles(); // Statik dosyaları sunma

// SignalR endpoint'i ekle
app.MapHub<ChatHub>("/chatHub");

// API Controller'ları endpoint olarak ekle
app.MapControllers();

app.Run();