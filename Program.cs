
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using sheep.Data;
using sheep.Services;

var builder = WebApplication.CreateBuilder(args);

// MVC
builder.Services.AddControllersWithViews();

// SQL Server Database
var connectionString = builder.Configuration
    .GetConnectionString("DefaultConnection");

builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(connectionString));

// Identity: Users and Roles
builder.Services
    .AddIdentity<ApplicationUser, IdentityRole>()
    .AddEntityFrameworkStores<ApplicationDbContext>()
    .AddDefaultTokenProviders();

var app = builder.Build();

// Configure the HTTP request pipeline
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Account}/{action=Login}/{id?}");

await IdentitySeeder.SeedAsync(app.Services);





using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider
        .GetRequiredService<ApplicationDbContext>();

    string[] barnNames =
    {
        "A", "B", "C", "D", "E",
        "F", "G", "H", "J", "K"
    };

    foreach (var name in barnNames)
    {
        if (!db.Set<sheep.Models.Barn>()
            .Any(b => b.Name == name))
        {
            db.Set<sheep.Models.Barn>().Add(
                new sheep.Models.Barn
                {
                    Name = name
                });
        }
    }

    db.SaveChanges();
}

app.Run();
