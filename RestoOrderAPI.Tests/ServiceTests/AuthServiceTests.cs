using Microsoft.Extensions.Configuration;
using Moq;
using RestoOrderAPI.Application.DTOs.Auth;
using RestoOrderAPI.Application.DTOs.Users;
using RestoOrderAPI.Application.Services;
using RestoOrderAPI.Core.Entities;
using RestoOrderAPI.Core.Enums;
using RestoOrderAPI.Core.Interfaces;
using Xunit;

namespace RestoOrderAPI.Tests.ServiceTests;

public class AuthServiceTests
{
    private readonly Mock<IUserRepository> _userRepository;
    private readonly IConfiguration _configuration;
    private readonly AuthService _authService;

    public AuthServiceTests()
    {
        _userRepository = new Mock<IUserRepository>();

        var settings = new Dictionary<string, string?>
        {
            {
                "Jwt:Key",
                "YourSuperSecretKeyHereAtLeast32CharactersLongForJWT!"
            },
            {
                "Jwt:Issuer",
                "RestoOrderAPI"
            },
            {
                "Jwt:Audience",
                "RestoOrderAPIClient"
            }
        };

        _configuration =
            new ConfigurationBuilder()
                .AddInMemoryCollection(settings)
                .Build();

        _authService =
            new AuthService(
                _userRepository.Object,
                _configuration);
    }

    [Fact]
    public async Task LoginAsync_WithValidCredentials_ReturnsToken()
    {
        var user = new User
        {
            Id = 1,
            Email = "test@test.com",
            PasswordHash =
                PasswordHasher.Hash("123456"),
            Role = UserRole.Customer
        };

        _userRepository
            .Setup(x => x.GetByEmailAsync(user.Email))
            .ReturnsAsync(user);

        var result =
            await _authService.LoginAsync(
                new LoginDto
                {
                    Email = user.Email,
                    Password = "123456"
                });

        Assert.NotNull(result);
        Assert.NotNull(result!.Token);
    }

    [Fact]
    public async Task LoginAsync_WithWrongPassword_ReturnsNull()
    {
        var user = new User
        {
            Email = "test@test.com",
            PasswordHash =
                PasswordHasher.Hash("123456")
        };

        _userRepository
            .Setup(x => x.GetByEmailAsync(user.Email))
            .ReturnsAsync(user);

        var result =
            await _authService.LoginAsync(
                new LoginDto
                {
                    Email = user.Email,
                    Password = "wrong"
                });

        Assert.Null(result);
    }

    [Fact]
    public async Task RegisterAsync_WithExistingEmail_ThrowsException()
    {
        _userRepository
            .Setup(x => x.GetByEmailAsync("test@test.com"))
            .ReturnsAsync(new User());

        await Assert.ThrowsAsync<InvalidOperationException>(
            () =>
                _authService.RegisterAsync(
                    new CreateUserDto
                    {
                        FirstName = "Test",
                        LastName = "User",
                        Email = "test@test.com",
                        Password = "123456"
                    }));
    }
}