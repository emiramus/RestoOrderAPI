using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using Moq;
using RestoOrderAPI.API.Controllers;
using RestoOrderAPI.Application.DTOs.MenuItems;
using RestoOrderAPI.Core.Entities;
using RestoOrderAPI.Core.Interfaces;
using Xunit;

namespace RestoOrderAPI.Tests.ControllerTests;

public class MenuItemsControllerTests
{
    [Fact]
    public async Task GetById_ReturnsNotFound_WhenMenuItemDoesNotExist()
    {
        var repository = new Mock<IMenuItemRepository>();
        var mapper = new Mock<IMapper>();

        repository.Setup(x => x.GetByIdAsync(1))
            .ReturnsAsync((MenuItem?)null);

        var controller =
            new MenuItemsController(
                repository.Object,
                mapper.Object);

        var result = await controller.GetById(1);

        Assert.IsType<NotFoundResult>(result);
    }

    [Fact]
    public async Task Delete_ReturnsNotFound_WhenMenuItemDoesNotExist()
    {
        var repository = new Mock<IMenuItemRepository>();
        var mapper = new Mock<IMapper>();

        repository.Setup(x => x.GetByIdAsync(1))
            .ReturnsAsync((MenuItem?)null);

        var controller =
            new MenuItemsController(
                repository.Object,
                mapper.Object);

        var result = await controller.Delete(1);

        Assert.IsType<NotFoundResult>(result);
    }
}