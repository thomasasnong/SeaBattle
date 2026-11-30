using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using PRG.EVA01.SeaBattle.Models;
using PRG.EVA01.SeaBattle.Repositories;
using PRG.EVA01.SeaBattle.Repositories.Interfaces;
using PRG.EVA01.SeaBattle.Services;
using PRG.EVA01.SeaBattle.Services.Interfaces;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

var connectionString = builder.Configuration.GetConnectionString("DefaultConnection"); 
builder.Services.AddDbContext<SeaBattleDbContext>(options => options.UseSqlServer(connectionString));

builder.Services.AddTransient<ISeaBattleService, SeaBattleService>();
builder.Services.AddTransient<ISeaBattleRepository, SeaBattleRepository>();

builder.Services.AddDefaultIdentity<IdentityUser>(options => options.SignIn.RequireConfirmedAccount = true)
    .AddRoles<IdentityRole>()
    .AddEntityFrameworkStores<SeaBattleDbContext>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();

app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "throwBomb",
    pattern: "ThrowBomb/{gameId}",
    defaults: new { controller = "SeaBattle", action = "ThrowBomb" }
);

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

app.MapRazorPages();

app.Run();
