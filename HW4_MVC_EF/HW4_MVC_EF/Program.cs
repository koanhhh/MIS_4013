using Microsoft.EntityFrameworkCore;
using HW4_MVC_EF.Models;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

// dùng đúng DbContext sinh ra từ EF
builder.Services.AddDbContext<DB_128040_practiceContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("MovieDb")));

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.UseAuthorization();

// (tuỳ chọn) map URL /Directors/Info/{id}
app.MapControllerRoute(
    name: "director-info",
    pattern: "Directors/Info/{id:int}",
    defaults: new { controller = "Directors", action = "Info" });

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
