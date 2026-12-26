using Moq;
using Moq.EntityFrameworkCore;
using Refacto.DotNet.Controllers.Database.Context;
using Refacto.DotNet.Controllers.Entities;
using Refacto.DotNet.Controllers.Services;
using Refacto.DotNet.Controllers.Services.Impl;

namespace Refacto.DotNet.Controllers.Tests.Services;

public class ProductServiceTests
{
    private readonly Mock<INotificationService> _mockNotificationService;
    private readonly Mock<AppDbContext> _mockDbContext;
    private readonly ProductService _productService;

    public ProductServiceTests()
    {
        _mockNotificationService = new Mock<INotificationService>();
        _mockDbContext = new Mock<AppDbContext>();
        _ = _mockDbContext.Setup(x => x.Products).ReturnsDbSet(Array.Empty<Product>());
        _productService = new ProductService(_mockNotificationService.Object, _mockDbContext.Object);
    }

    [Theory]
    [InlineData("NORMAL")]
    [InlineData("SEASONAL")]
    public void ProcessOrderedProduct_WhenRestockIsPossible_ShouldNotifyDelayOnce(string productType)
    {
        var today = DateTime.Today;

        Product product = new()
        {
            LeadTime = 2,
            Available = 0,
            Type = productType,
            Name = "RJ45 Cable",
            SeasonStartDate = today.AddDays(-5),
            SeasonEndDate = today.AddDays(10)
        };

        _productService.ProcessOrderedProduct(product);

        Assert.Equal(0, product.Available);
        Assert.Equal(2, product.LeadTime);

        _mockNotificationService.Verify(service => service.SendDelayNotification(product.LeadTime, product.Name), Times.Once());
        _mockNotificationService.VerifyNoOtherCalls();

        _mockDbContext.Verify(ctx => ctx.SaveChanges(), Times.Once());
    }
}

