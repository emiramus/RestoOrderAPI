using Microsoft.EntityFrameworkCore;
using RestoOrderAPI.Core.Entities;
using RestoOrderAPI.Infrastructure.Data;
using RestoOrderAPI.Infrastructure.Repositories;
using Xunit;

namespace RestoOrderAPI.Tests.RepositoryTests;

public class MenuItemRepositoryTests
{
    [Fact]
    public async Task GetPagedAsync_ReturnsItems()
    {
        var options =
            new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseInMemoryDatabase(
                    Guid.NewGuid().ToString())
                .Options;

        using var context =
            new ApplicationDbContext(options);

        var category = new Category
        {
            Name = "Pizza"
        };

        context.Categories.Add(category);

        context.MenuItems.Add(
            new MenuItem
            {
                Name = "Margherita",
                Price = 10,
                Category = category
            });

        await context.SaveChangesAsync();

        var repository =
            new MenuItemRepository(context);

        var result =
            await repository.GetPagedAsync(
                1,
                10,
                null,
                null);

        Assert.Single(result);
    }
}