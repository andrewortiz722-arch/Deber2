
using Deber2.Data;
using Deber2.Repositories;
using Microsoft.EntityFrameworkCore;
using Deber2.Repositories;
using Deber2.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddScoped<TipoMantenimientoRepository>();
builder.Services.AddScoped<TipoMantenimientoService>();
builder.Services.AddScoped<MantenimientoRepository>();
builder.Services.AddScoped<MantenimientoService>();
builder.Services.AddControllersWithViews();

builder.Services.AddScoped<VehiculoService>();

builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultConnection")
    ));


builder.Services.AddScoped<Conexion>();
builder.Services.AddScoped<VehiculoRepository>();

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
    pattern: "{controller=Mantenimientos}/{action=Index}/{id?}");

app.Run();
