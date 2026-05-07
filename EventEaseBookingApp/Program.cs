// Code Attribution
// Usage: ASP.NET Core MVC application setup, DbContext registration, BlobService registration
// Author: Microsoft
// Link: https://learn.microsoft.com/en-us/aspnet/core/fundamentals/?view=aspnetcore-8.0
// Date Accessed: May 2026

using Microsoft.EntityFrameworkCore;
using EventEaseBookingApp.Data;
using EventEaseBookingApp.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

// Register DbContext with SQL Server (LocalDB)
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// Register BlobStorageService as singleton
builder.Services.AddSingleton(provider =>
    new BlobStorageService(
        builder.Configuration.GetConnectionString("AzureStorage"),
        "venue-images"));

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

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();