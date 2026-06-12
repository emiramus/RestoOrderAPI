using Microsoft.EntityFrameworkCore;
using RestoOrderAPI.Core.Entities;
using RestoOrderAPI.Infrastructure.Data;
using RestoOrderAPI.Infrastructure.Repositories;
using Xunit;

namespace RestoOrderAPI.Tests.RepositoryTests;

public class UserRepositoryTests
{
    [Fact]
    public async Task GetByEmailAsync_ReturnsUser()
    {
        var options =
            new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseInMemoryDatabase(
                    Guid.NewGuid().ToString())
                .Options;

        using var context =
            new ApplicationDbContext(options);

        context.Users.Add(
            new User
            {
                Email = "test@test.com"
            });

        await context.SaveChangesAsync();

        var repository =
            new UserRepository(context);

        var result =
            await repository.GetByEmailAsync(
                "test@test.com");

        Assert.NotNull(result);
    }
}