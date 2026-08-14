using System.Timers;
using Microsoft.AspNetCore.Mvc;
using Moq;
using OnlineShoppingApplication.Controllers;
using OnlineShoppingApplication.DTO;
using OnlineShoppingApplication.Models;
using OnlineShoppingApplication.Service;

namespace TestProject1;

public class ControllerTests
{
    [Fact]
    public void GetAllProducts_ReturnsAllProducts()
    {
        var products = new List<Product>
        {
            new() { ProductId = 1, ProductName = "Laptop" },
            new() { ProductId = 2, ProductName = "Phone" }
        };
        var serviceMock = new Mock<IProductService>();
        serviceMock.Setup(service => service.GetAllProducts()).Returns(products);
        var controller = new ProductsController(serviceMock.Object);

        var result = controller.GetAllProducts();

        var okResult = Assert.IsType<OkObjectResult>(result);
        Assert.Same(products, okResult.Value);
        serviceMock.Verify(service => service.GetAllProducts(), Times.Once);
    }

    [Fact]
    public void GetProductById_ReturnsRequestedProduct()
    {
        var product = new Product { ProductId = 1, ProductName = "Laptop" };
        var serviceMock = new Mock<IProductService>();
        serviceMock.Setup(service => service.GetProductById(1)).Returns(product);
        var controller = new ProductsController(serviceMock.Object);

        var result = controller.GetProductById(1);

        var okResult = Assert.IsType<OkObjectResult>(result);
        Assert.Same(product, okResult.Value);
        serviceMock.Verify(service => service.GetProductById(1), Times.Once);
    }

    [Fact]
    public void Register_ReturnsRegisteredUser()
    {
        var request = new UserRegisterDto
        {
            Name = "Ravi",
            Email = "ravi@example.com",
            Password = "password",
            Mobile = "9876543210"
        };
        var response = new UserResponseDto
        {
            UserId = 1,
            Name = request.Name,
            Email = request.Email,
            Mobile = request.Mobile
        };
        var serviceMock = new Mock<IUserService>();
        serviceMock.Setup(service => service.Register(request)).Returns(response);
        var controller = new UserController(serviceMock.Object);

        var result = controller.Register(request);

        var okResult = Assert.IsType<OkObjectResult>(result);
        Assert.Same(response, okResult.Value);
        serviceMock.Verify(service => service.Register(request), Times.Once);
    }

    [Fact]
    public void Login_ReturnsLoggedInUser()
    {
        var request = new UserLoginDto
        {
            Email = "ravi@example.com",
            Password = "password"
        };
        var response = new UserResponseDto
        {
            UserId = 1,
            Name = "Ravi",
            Email = request.Email,
            Mobile = "9876543210"
        };
        var serviceMock = new Mock<IUserService>();
        serviceMock.Setup(service => service.Login(request)).Returns(response);
        var controller = new UserController(serviceMock.Object);

        var result = controller.Login(request);

        var okResult = Assert.IsType<OkObjectResult>(result);
        Assert.Same(response, okResult.Value);
        serviceMock.Verify(service => service.Login(request), Times.Once);
    }
}