using Microsoft.EntityFrameworkCore;
using HastaneRandevuSimulasyonu.Data;
using HastaneRandevuSimulasyonu.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddSingleton<OperationHistory>();
builder.Services.AddScoped<HospitalSimulationService>();
builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromHours(2);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});

// Add services to the container.
builder.Services.AddControllersWithViews(options =>
{
    // Tüm POST isteklerinde CSRF (anti-forgery) doğrulaması
    options.Filters.Add(new Microsoft.AspNetCore.Mvc.AutoValidateAntiforgeryTokenAttribute());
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
app.UseRouting();
app.UseSession();

app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

// Geliştirme ortamında accounts.txt içindeki hesapları ekle (mevcut hesaplara dokunmaz)
if (app.Environment.IsDevelopment())
{
    using (var scope = app.Services.CreateScope())
    {
        AccountSeeder.Seed(scope.ServiceProvider, app.Environment.ContentRootPath);
    }
}

app.Run();