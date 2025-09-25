using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using ProductCRUDWithImage.Data;

var builder = WebApplication.CreateBuilder(args);

// 1️⃣ Connection String
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
                      ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");

// 2️⃣ Add DbContext
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(connectionString));

// 3️⃣ Identity Configuration (RequireConfirmedAccount = false for simplicity)
builder.Services.AddDefaultIdentity<IdentityUser>(options =>
{
    options.SignIn.RequireConfirmedAccount = false;
})
.AddEntityFrameworkStores<ApplicationDbContext>();

// 4️⃣ Razor Pages + MVC Support
builder.Services.AddControllersWithViews();
builder.Services.AddDatabaseDeveloperPageExceptionFilter();

var app = builder.Build();

// 5️⃣ Middleware Configuration
if (app.Environment.IsDevelopment())
{
    app.UseMigrationsEndPoint(); // for development
}
else
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthentication(); // Must come before Authorization
app.UseAuthorization();

// 6️⃣ Route Configuration
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.MapRazorPages();

app.Run();
