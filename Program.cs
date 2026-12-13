using System.Diagnostics; // для Stopwatch
using CityTransport; // для SeedData
using CityTransport.Data; // для AppDbContext
using CityTransport.Services; // для сервісу
using Microsoft.AspNetCore.Identity; // для Identity
using Microsoft.EntityFrameworkCore; // для UseSqlServer

var builder = WebApplication.CreateBuilder(args); // створюємо будівельник застосунку
builder.Services.AddRazorPages().AddMvcOptions(o => // підключаємо Razor Pages
{
    o.ModelBindingMessageProvider.SetValueMustNotBeNullAccessor(_ => "Поле обов'язкове"); // повідомлення про порожнє поле
    o.ModelBindingMessageProvider.SetValueMustBeANumberAccessor(f => $"Поле {f} має бути числом"); // повідомлення про не число
});
builder.Services.AddDbContext<AppDbContext>(options => // підключаємо базу даних
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"))); // рядок підключення з appsettings.json
builder.Services.AddDefaultIdentity<IdentityUser>() // підключаємо вхід і реєстрацію
    .AddRoles<IdentityRole>() // підключаємо ролі
    .AddEntityFrameworkStores<AppDbContext>(); // користувачі зберігаються в нашій базі
builder.Services.AddScoped<ITransportService, TransportService>(); // реєструємо сервіс

var app = builder.Build(); // збираємо застосунок

using (var scope = app.Services.CreateScope()) // область для отримання сервісів
{
    await SeedData.CreateUsersAsync(scope.ServiceProvider); // створюємо ролі та користувачів
}

if (!app.Environment.IsDevelopment()) // якщо не Development
{
    app.UseExceptionHandler("/Error"); // сторінка помилки
}

app.Use(async (context, next) => // власний middleware
{
    var logger = context.RequestServices.GetRequiredService<ILogger<Program>>(); // отримуємо логер
    var sw = Stopwatch.StartNew(); // запускаємо таймер
    await next(); // передаємо запит далі
    sw.Stop(); // зупиняємо таймер
    logger.LogInformation("{Method} {Path} -> {StatusCode} за {Elapsed} мс", // пишемо в журнал
        context.Request.Method, context.Request.Path, context.Response.StatusCode, sw.ElapsedMilliseconds); // метод, шлях, код, час
});

app.UseStaticFiles(); // файли з wwwroot
app.UseRouting(); // маршрутизація
app.UseAuthentication(); // визначаємо, хто користувач
app.UseAuthorization(); // перевіряємо права доступу
app.MapRazorPages(); // маршрути сторінок
app.MapGet("/ping", () => "pong"); // адреса /ping

app.Run(); // запуск
