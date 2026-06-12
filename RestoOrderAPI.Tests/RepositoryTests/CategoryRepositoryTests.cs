using Microsoft.EntityFrameworkCore;
using RestoOrderAPI.Core.Entities;
using RestoOrderAPI.Infrastructure.Data;
using RestoOrderAPI.Infrastructure.Repositories;
using Xunit;

namespace RestoOrderAPI.Tests.RepositoryTests;

public class CategoryRepositoryTests
{
    [Fact]
    public async Task GetByNameAsync_ReturnsCategory()
    {
        var options =
            new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseInMemoryDatabase(
                    Guid.NewGuid().ToString())
                .Options;

        using var context =
            new ApplicationDbContext(options);

        context.Categories.Add(
            new Category
            {
                Name = "Pizza"
            });

        await context.SaveChangesAsync();

        var repository =
            new CategoryRepository(context);

        var result =
            await repository.GetByNameAsync(
                "Pizza");

        Assert.NotNull(result);
    }
}