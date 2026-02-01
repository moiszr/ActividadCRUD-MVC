using Microsoft.EntityFrameworkCore;
using ActividadCRUD.Data;

var builder = WebApplication.CreateBuilder(args);

// 1. Agregar servicios (MVC)
builder.Services.AddControllersWithViews();

// 2. CONFIGURACIÓN DE BASE DE DATOS (¡Esta es la línea que te falta!)
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection")));

var app = builder.Build();

// 3. Configuración del pipeline HTTP
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Tareas}/{action=Index}/{id?}");

app.Run();