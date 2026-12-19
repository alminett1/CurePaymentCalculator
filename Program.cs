using CurePaymentCalculator;
using CurePaymentCalculator.Data;
using CurePaymentCalculator.Middleware;
using CurePaymentCalculator.Models;
using CurePaymentCalculator.Options;
using CurePaymentCalculator.Services;
using Microsoft.EntityFrameworkCore;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;

var builder = WebApplication.CreateBuilder(args);

//Set up the data directory
var dataDir = Path.Combine(builder.Environment.ContentRootPath, "Data");
Directory.CreateDirectory(dataDir);

//Create the SQLite connection
builder.Services.AddDbContext<CureDbContext>(options =>
    options.UseSqlite($"Data Source={Path.Combine(dataDir, "cure.db")}"));

//Bind SiteOptions and add the interest calculator
builder.Services.Configure<SiteOptions>(builder.Configuration.GetSection("SiteOptions"));
builder.Services.AddSingleton<InterestCalculator>();

//Handles the pay stub images
builder.Services.AddSingleton<ImageService>();

//App version shown by /health
builder.Services.AddSingleton(new AppInfo("1.0.0"));

//Configure cookie authentication
builder.Services.AddAuthentication("Cookies")
    .AddCookie("Cookies", options =>
    {
        options.LoginPath = "/Account/Login";

        //API calls get a 401 error instead of the login page
        options.Events.OnRedirectToLogin = context =>
        {
            if (context.Request.Path.StartsWithSegments("/api"))
                context.Response.StatusCode = 401;
            else
                context.Response.Redirect(context.RedirectUri);
            return Task.CompletedTask;
        };
    });

// Add services to the container.
builder.Services.AddControllersWithViews();
builder.Services.AddRazorPages();

var app = builder.Build();

//Seed the admin user with a hashed password
var usersFile = Path.Combine(dataDir, "users.json");
if (!File.Exists(usersFile))
{
    var hash = Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes("Password123")));
    var users = new[] { new User { Username = "admin", PasswordHash = hash } };
    File.WriteAllText(usersFile, JsonSerializer.Serialize(users, new JsonSerializerOptions { WriteIndented = true }));
}

//Log every request to logs/app.log
app.UseMiddleware<RequestLoggingMiddleware>();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles(); //needed to show uploaded images
app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

app.MapRazorPages()
    .WithStaticAssets();

//Health endpoint
app.MapGet("/health", (AppInfo info) => Results.Json(new
{
    status = "Healthy",
    appVersion = info.Version,
    timestamp = DateTime.UtcNow.ToString("o")
}));

app.Run();
