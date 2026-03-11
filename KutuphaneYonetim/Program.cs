using KutuphaneYonetim.Data;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);
// DB Baðlantýsý
builder.Services.AddDbContext<KutuphaneContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddControllersWithViews();

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.UseAuthorization();

// Varsayýlan açýlýþ sayfasý Kitaplar/Index yapýldý
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Kitaplar}/{action=Index}/{id?}");

app.Run();