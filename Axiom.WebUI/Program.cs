using Axiom.DataAccessLayer.Concrete;

var builder = WebApplication.CreateBuilder(args);

// Servisleri ekle
builder.Services.AddControllersWithViews();
builder.Services.AddSession();

var app = builder.Build();

// === AKILLI OTO-VERİ BESLEME TETİKLEYİCİSİ ===
using (var scope = app.Services.CreateScope())
{
    try
    {
        var context = new Context();
        context.SeedData(); // Veritabanı boşsa 16+ premium aracı otomatik basar!
    }
    catch (Exception ex)
    {
        // Gerekirse hata loglanabilir
    }
}

// HTTP istek boru hattını yapılandır
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseSession();
app.UseAuthorization();

app.MapControllerRoute(
    name: "areas",
    pattern: "{area:exists}/{controller=AdminCar}/{action=Index}/{id?}"
);

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}"
);

app.Run();