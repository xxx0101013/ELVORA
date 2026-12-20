using ELVORA.Models;
using Microsoft.EntityFrameworkCore;

namespace ELVORA.Data;

public static class DbInitializer
{
    public static async Task InitializeAsync(ApplicationDbContext context)
    {
        await context.Database.EnsureCreatedAsync();

        if (await context.Rooms.AnyAsync())
        {
            return;
        }

        var rooms = new List<Room>
        {
            new()
            {
                Name = "Лесной уют",
                Category = "Стандарт",
                Description = "Уютный номер с видом на сосновый лес, большой кроватью и всем необходимым для спокойного отдыха.",
                PricePerNight = 6500,
                Capacity = 2,
                ImageUrl = "/images/room-forest.jpg",
                IsAvailable = true
            },
            new()
            {
                Name = "Тихая терраса",
                Category = "Комфорт",
                Description = "Светлый номер с собственной террасой, мягкой мебелью и живописным видом на природу.",
                PricePerNight = 8500,
                Capacity = 2,
                ImageUrl = "/images/room-terrace.jpg",
                IsAvailable = true
            },
            new()
            {
                Name = "Загородная резиденция",
                Category = "Люкс",
                Description = "Просторный номер с отдельной гостиной, панорамными окнами и изысканным интерьером.",
                PricePerNight = 12500,
                Capacity = 3,
                ImageUrl = "/images/room-suite.jpg",
                IsAvailable = true
            },
            new()
            {
                Name = "Семейный уголок",
                Category = "Семейный",
                Description = "Комфортное пространство для семейного отдыха с дополнительными спальными местами.",
                PricePerNight = 10500,
                Capacity = 4,
                ImageUrl = "/images/room-family.jpg",
                IsAvailable = true
            }
        };

        await context.Rooms.AddRangeAsync(rooms);
        await context.SaveChangesAsync();
    }
}
