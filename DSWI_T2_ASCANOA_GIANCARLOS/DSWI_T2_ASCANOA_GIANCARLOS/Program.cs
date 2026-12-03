using DSWI_T2_ASCANOA_GIANCARLOS.Data;
using DSWI_T2_ASCANOA_GIANCARLOS.Interfaces;
using DSWI_T2_ASCANOA_GIANCARLOS.Repositories;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Configuración de servicios MVC
builder.Services.AddControllersWithViews();

// Conexión a SQL Server con Entity Framework Core
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultConnection")));

// Inyección de dependencias - Estudiantes
builder.Services.AddScoped<IStudentRepository, StudentRepository>();

// Inyección de dependencias - Cursos
builder.Services.AddScoped<ICourseRepository, CourseRepository>();

var app = builder.Build();

// Configuración del manejo de errores
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

// Configuración de solicitudes HTTP
app.UseHttpsRedirection();

app.UseRouting();

app.UseAuthorization();

// Archivos estáticos
app.MapStaticAssets();

// Rutas para Web API - Pregunta 02
app.MapControllers();

// Ruta principal MVC - Pregunta 01
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

app.Run();
