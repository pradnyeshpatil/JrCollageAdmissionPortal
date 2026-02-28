
using Microsoft.AspNetCore.Identity.UI.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using JuniorCollegeAdmissionSystem.Data;
using JuniorCollegeAdmissionSystem.Services;


var builder = WebApplication.CreateBuilder(args);


// Add services to the container.
// var connectionString = builder.Configuration.GetConnectionString("DefaultConnection") ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddDatabaseDeveloperPageExceptionFilter();

builder.Services
    .AddIdentity<IdentityUser, IdentityRole>(options =>
    {
        options.SignIn.RequireConfirmedAccount = false;
    })
    .AddEntityFrameworkStores<ApplicationDbContext>()
    .AddDefaultTokenProviders();
builder.Services.AddControllersWithViews();
builder.Services.AddRazorPages();

// Register dummy email sender (use fully qualified name to avoid ambiguity)
builder.Services.AddSingleton<Microsoft.AspNetCore.Identity.UI.Services.IEmailSender, JuniorCollegeAdmissionSystem.Services.NoOpEmailSender>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseMigrationsEndPoint();
}
else
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}


app.UseHttpsRedirection();
app.UseRouting();

app.UseAuthorization();


// Seed roles and create default admin user if not exists
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    await JuniorCollegeAdmissionSystem.Data.DbInitializer.SeedRolesAsync(services);

    // Create default admin user if not exists
    var userManager = services.GetRequiredService<UserManager<IdentityUser>>();
    var adminEmail = "admin@college.local";
    var adminPassword = "Admin@12345"; // Change after first login
    if (await userManager.FindByEmailAsync(adminEmail) == null)
    {
        var adminUser = new IdentityUser { UserName = adminEmail, Email = adminEmail, EmailConfirmed = true };
        var result = await userManager.CreateAsync(adminUser, adminPassword);
        if (result.Succeeded)
        {
            await userManager.AddToRoleAsync(adminUser, "Admin");
        }
        // Optionally log or handle errors here
    }
}

app.MapStaticAssets();


app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.MapRazorPages();

app.Run();
