using DSW1_T2_Grupo2.Data;
using DSW1_T2_Grupo2.Interfaces;
using DSW1_T2_Grupo2.Mappings;
using DSW1_T2_Grupo2.Repositories;
using DSW1_T2_Grupo2.Services;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Configuracion de servicios MVC
builder.Services.AddControllersWithViews();

// Conexion a SQL Server con Entity Framework Core
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultConnection")));

// Inyeccion de dependencias - Estudiantes
builder.Services.AddScoped<IStudentRepository, StudentRepository>();

// Inyeccion de dependencias - Cursos
builder.Services.AddScoped<ICourseRepository, CourseRepository>();
builder.Services.AddScoped<CourseService>();
builder.Services.AddAutoMapper(_ => { }, typeof(AutoMapperProfile).Assembly);

var app = builder.Build();

// Configuracion del manejo de errores
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

// Configuracion de solicitudes HTTP
app.UseHttpsRedirection();

app.UseRouting();

app.UseAuthorization();

// Archivos estaticos
app.MapStaticAssets();

// Rutas para Web API - Pregunta 02
app.MapControllers();

// Ruta principal MVC - Pregunta 01
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

app.Run();
