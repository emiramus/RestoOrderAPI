using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using RestoOrderAPI.Core.Entities;

namespace RestoOrderAPI.Infrastructure.Data;

public static class DbSeeder
{
    public static async Task SeedAsync(
        ApplicationDbContext context)
    {
        if (context.Categories.Any())
            return;

        var pizza = new Category
        {
            Name = "Pizza"
        };

        var drinks = new Category
        {
            Name = "Drinks"
        };

        context.Categories.AddRange(
            pizza,
            drinks);

        await context.SaveChangesAsync();

        context.MenuItems.AddRange(
            new MenuItem
            {
                Name = "Margherita",
                Description = "Classic Pizza",
                Price = 8.99m,
                CategoryId = pizza.Id,
                IsAvailable = true
            },

            new MenuItem
            {
                Name = "Pepperoni",
                Description = "Pepperoni Pizza",
                Price = 10.99m,
                CategoryId = pizza.Id,
                IsAvailable = true
            },

            new MenuItem
            {
                Name = "Coca Cola",
                Description = "Drink",
                Price = 2.50m,
                CategoryId = drinks.Id,
                IsAvailable = true
            }
        );

        await context.SaveChangesAsync();
    }
}