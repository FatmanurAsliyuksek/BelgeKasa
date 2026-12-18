using BelgeKasa.Data;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();
builder.Services.AddDbContext<AppDbContext>(o => o.UseSqlite("Data Source=belgekasa.db"));

// Mobil uygulama (Expo) için CORS izni
builder.Services.AddCors(options =>
{
    options.AddPolicy("MobilIzin", policy =>
        policy.AllowAnyOrigin().AllowAnyHeader().AllowAnyMethod());
});

var app = builder.Build();
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<BelgeKasa.Data.AppDbContext>();
    db.Database.EnsureCreated();
}

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();

// CORS politikasını devreye al (UseRouting'den sonra, UseAuthorization'dan önce olmalı)
app.UseCors("MobilIzin");

app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Belgeler}/{action=Index}/{id?}")
    .WithStaticAssets();

app.Run();