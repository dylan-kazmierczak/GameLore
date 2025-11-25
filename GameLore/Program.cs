using GameLore.Models;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

// Configure EF Core - SQL Server
builder.Services.AddDbContext<GameLoreContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("GameLoreContext")));

builder.Services.AddRouting(options =>
{
    options.LowercaseUrls = true;
    // Do not append trailing slashes - redirects for trailing slashes can break POST requests
    // options.AppendTrailingSlash = true;
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

// Map article details route without the 'Details' segment: /Articles/{id}
app.MapControllerRoute(
    name: "articleDetails",
    pattern: "Articles/{id:int}",
    defaults: new { controller = "Articles", action = "Details" });

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
