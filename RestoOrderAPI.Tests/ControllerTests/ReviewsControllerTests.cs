using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using Moq;
using RestoOrderAPI.API.Controllers;
using RestoOrderAPI.Core.Entities;
using RestoOrderAPI.Core.Interfaces;
using Xunit;

namespace RestoOrderAPI.Tests.ControllerTests;

public class ReviewsControllerTests
{
    [Fact]
    public async Task GetById_ReturnsNotFound_WhenReviewDoesNotExist()
    {
        var repository = new Mock<IReviewRepository>();
        var mapper = new Mock<IMapper>();

        repository
            .Setup(x => x.GetByIdAsync(1))
            .ReturnsAsync((Review?)null);

        var controller =
            new ReviewsController(
                repository.Object,
                mapper.Object);

        var result =
            await controller.GetById(1);

        Assert.IsType<NotFoundResult>(result);
    }
}