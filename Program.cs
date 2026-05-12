using Microsoft.EntityFrameworkCore;
using TouristGuide.Data;
using TouristGuide.Models;
using System.Linq;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite("Data Source=touristguide.db"));

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    var context = services.GetRequiredService<AppDbContext>();


    context.Database.EnsureCreated();


    if (!context.Cities.Any())
    {
        // Создаем города
        var moscow = new City
        {
            Name = "Москва",
            Region = "Московская область",
            Population = 13000000,
            History = "Москва была основана в 1147 году и является столицей России.",
            ImageUrl = "/images/cities/moscow.jpg",
        };

        var spb = new City
        {
            Name = "Санкт-Петербург",
            Region = "Ленинградская область",
            Population = 5500000,
            History = "Санкт-Петербург был основан Петром I в 1703 году.",
            ImageUrl = "/images/cities/spb.jpg",
        };

        context.Cities.AddRange(moscow, spb);
        context.SaveChanges(); // Сохраняем города, чтобы получить их ID


        context.Attractions.AddRange(
            new Attraction
            {
                Name = "Красная площадь",
                Description = "Главная площадь страны.",
                History = "Центр общественной и политической жизни России.",
                ImageUrl = "/images/attractions/red_square.jpg",
                WorkingHours = "24/7",
                Price = null, // Бесплатно
                CityId = moscow.Id
            },
            new Attraction
            {
                Name = "Эрмитаж",
                Description = "Один из крупнейших музеев мира.",
                History = "Создан Екатериной II в 1764 году.",
                ImageUrl = "/images/attractions/erm.jpeg",
                WorkingHours = "11:00 - 18:00",
                Price = 500,
                CityId = spb.Id
            }
        );

        context.SaveChanges();
        Console.WriteLine("Данные успешно добавлены в базу!");
    }
}

app.UseStaticFiles();
app.UseRouting();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Cities}/{action=Index}/{id?}");

app.Run();