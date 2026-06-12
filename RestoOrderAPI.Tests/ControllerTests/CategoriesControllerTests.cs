using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using Moq;
using RestoOrderAPI.API.Controllers;
using RestoOrderAPI.Application.DTOs.Categories;
using RestoOrderAPI.Application.Mappings;
using RestoOrderAPI.Core.Entities;
using RestoOrderAPI.Core.Interfaces;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Xunit;

namespace RestoOrderAPI.Tests.ControllerTests;

public class CategoriesControllerTests
{
    private readonly Mock<ICategoryRepository> _mockRepository;
    private readonly IMapper _mapper;
    private readonly CategoriesController _controller;

    public CategoriesControllerTests()
    {
        _mockRepository = new Mock<ICategoryRepository>();

        var config = new MapperConfiguration(cfg => cfg.AddProfile<MappingProfile>());
        _mapper = config.CreateMapper();

        _controller = new CategoriesController(_mockRepository.Object, _mapper);
    }

    [Fact]
    public async Task GetAll_ShouldReturnAllCategories()
    {
        var categories = new List<Category>
        {
            new Category { Id = 1, Name = "Pizza" },
            new Category { Id = 2, Name = "Drinks" }
        };
        _mockRepository.Setup(x => x.GetAllAsync()).ReturnsAsync(categories);

        var result = await _controller.GetAll();

        var okResult = Assert.IsType<OkObjectResult>(result);
        var returnValue = Assert.IsType<List<CategoryDto>>(okResult.Value);
        Assert.Equal(2, returnValue.Count);
    }

    [Fact]
    public async Task GetById_WithValidId_ShouldReturnCategory()
    {
        var category = new Category { Id = 1, Name = "Pizza" };
        _mockRepository.Setup(x => x.GetByIdAsync(1)).ReturnsAsync(category);

        var result = await _controller.GetById(1);

        var okResult = Assert.IsType<OkObjectResult>(result);
        var returnValue = Assert.IsType<CategoryDto>(okResult.Value);
        Assert.Equal("Pizza", returnValue.Name);
    }

    [Fact]
    public async Task GetById_WithInvalidId_ShouldReturnNotFound()
    {
        _mockRepository.Setup(x => x.GetByIdAsync(999)).ReturnsAsync((Category?)null);

        var result = await _controller.GetById(999);

        Assert.IsType<NotFoundResult>(result);
    }

    [Fact]
    public async Task Create_WithValidData_ShouldCreateCategory()
    {
        var createDto = new CreateCategoryDto { Name = "New Category" };
        _mockRepository.Setup(x => x.GetByNameAsync("New Category")).ReturnsAsync((Category?)null);
        _mockRepository.Setup(x => x.AddAsync(It.IsAny<Category>()))
            .ReturnsAsync((Category c) => { c.Id = 1; return c; });

        var result = await _controller.Create(createDto);

        var okResult = Assert.IsType<OkObjectResult>(result);
        var returnValue = Assert.IsType<CategoryDto>(okResult.Value);
        Assert.Equal("New Category", returnValue.Name);
    }

    [Fact]
    public async Task Create_WithDuplicateName_ShouldReturnBadRequest()
    {
        var createDto = new CreateCategoryDto { Name = "Existing" };
        var existingCategory = new Category { Id = 1, Name = "Existing" };
        _mockRepository.Setup(x => x.GetByNameAsync("Existing")).ReturnsAsync(existingCategory);

        var result = await _controller.Create(createDto);

        Assert.IsType<BadRequestObjectResult>(result);
    }
}