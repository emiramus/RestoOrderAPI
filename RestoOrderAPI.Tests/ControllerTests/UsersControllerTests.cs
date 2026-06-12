using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using Moq;
using RestoOrderAPI.API.Controllers;
using RestoOrderAPI.Core.Entities;
using RestoOrderAPI.Core.Interfaces;
using Xunit;

namespace RestoOrderAPI.Tests.ControllerTests;

public class UsersControllerTests
{
    [Fact]
    public async Task GetById_ReturnsNotFound_WhenUserDoesNotExist()
    {
        var repository = new Mock<IUserRepository>();
        var mapper = new Mock<IMapper>();

        repository.Setup(x => x.GetByIdAsync(1))
            .ReturnsAsync((User?)null);

        var controller =
            new UsersController(
                repository.Object,
                mapper.Object);

        var result = await controller.GetById(1);

        Assert.IsType<NotFoundResult>(result);
    }
}