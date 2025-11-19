using Microsoft.EntityFrameworkCore;
using PassportSystem.Web.Data;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

// Добавляем базу данных SQLite
builder.Services.AddDbContext<PassportDbContext>(options =>
    options.UseSqlite("Data Source=passport.db"));

var app = builder.Build();

// Создаем базу данных при запуске
using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<PassportDbContext>();
    context.Database.EnsureCreated();
}

// УБЕРИТЕ HTTPS редирект для хостинга
// app.UseHttpsRedirection();

app.UseStaticFiles();
app.UseRouting();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();