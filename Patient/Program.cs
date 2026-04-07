using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Patient.Areas.Identity.Data;
using VMed.Data;
using Patient.Models;

var builder = WebApplication.CreateBuilder(args);
var connectionString = builder.Configuration.GetConnectionString("VMedContextConnection") ?? throw new InvalidOperationException("Connection string 'VMedContextConnection' not found.");

// Register Identity DbContext
builder.Services.AddDbContext<VMedContext>(options => options.UseSqlServer(builder.Configuration.GetConnectionString("MyDB")));

// Register main data DbContext (VmedDbContext)
builder.Services.AddDbContext<VmedDbContext>(options => options.UseSqlServer(builder.Configuration.GetConnectionString("MyDB")));

builder.Services.AddDefaultIdentity<ApplicationUser>(options => options.SignIn.RequireConfirmedAccount = true)
    .AddRoles<IdentityRole>()
    .AddEntityFrameworkStores<VMedContext>();

builder.Services.Configure<IdentityOptions>(options =>
{
    options.Password.RequireNonAlphanumeric = false;
    options.Password.RequireUppercase = false;
    options.Password.RequireLowercase = false;
    options.Password.RequireDigit = false;
});


// Add services to the container.
builder.Services.AddControllersWithViews();
builder.Services.AddRazorPages();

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

app.UseAuthentication();
app.UseAuthorization();

app.MapAreaControllerRoute(
    name: "doctorArea",
    areaName: "Doctor",
    pattern: "DoctorArea/{controller=Doctor}/{action=Index}/{id?}"
);

app.MapAreaControllerRoute(
    name: "adminArea",
    areaName: "Admin",
    pattern: "AdminArea/{controller=Admin}/{action=Index}/{id?}"
);

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.MapRazorPages();

app.Run();