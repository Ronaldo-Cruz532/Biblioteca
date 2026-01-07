using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.EntityFrameworkCore;
using Biblioteca.Models.Entities;
using Biblioteca.Repositories;
using Biblioteca.Services;

var builder = WebApplication.CreateBuilder(args);

// Cadena de conexión mejorada
builder.Services.AddDbContext<BibliotecaContext>(options =>
    options.UseMySql(
        builder.Configuration.GetConnectionString("DefaultConnection") + ";Pooling=true;Connect Timeout=30;",
        new MySqlServerVersion(new Version(8, 0, 44))
    )
);

// Servicios
builder.Services.AddScoped(typeof(Repository<>), typeof(Repository<>));
builder.Services.AddScoped<UsuarioService>();
builder.Services.AddScoped<LibroService>();

// Autenticación por cookies
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/Account/Login";
        options.LogoutPath = "/Account/Logout";
        options.AccessDeniedPath = "/Home/AccessDenied";
        options.ExpireTimeSpan = TimeSpan.FromDays(7);
        options.SlidingExpiration = true;
        options.Cookie.Name = "BibliotecaAuthCookie";
    });

builder.Services.AddAuthorization();
builder.Services.AddControllersWithViews();

var app = builder.Build();

// Chequeo de conexión a MySQL al iniciar la app
using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<BibliotecaContext>();
    try
    {
        if (context.Database.CanConnect())
        {
            Console.WriteLine("✅ Conexión a MySQL exitosa desde EF Core.");
        }
        else
        {
            Console.WriteLine("❌ No se pudo conectar a la base de datos.");
        }
    }
    catch (Exception ex)
    {
        Console.WriteLine($"❌ Error de conexión: {ex.Message}");
    }
}

// Middlewares
app.UseStaticFiles();
app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}"
);

app.Run();
