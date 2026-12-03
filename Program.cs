
using Microsoft.EntityFrameworkCore;
using T2Grupo7.Data;
using T2Grupo7.Repositories;
using T2Grupo7.Services;

var builder = WebApplication.CreateBuilder(args);

// Configurar MVC
builder.Services.AddControllersWithViews();

// Conexion a SQL Server
builder.Services.AddDbContext<AppDbContext>(
    options => options.UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultConnection")
    )
);

// Inyeccion de dependencias
builder.Services.AddScoped<IStudentRepository, StudentRepository>();
builder.Services.AddScoped<IStudentService, StudentService>();

var app = builder.Build();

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
    pattern: "{controller=Student}/{action=Index}/{id?}"
);

app.Run();
