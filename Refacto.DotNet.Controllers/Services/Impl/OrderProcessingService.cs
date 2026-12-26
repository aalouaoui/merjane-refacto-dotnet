using Microsoft.EntityFrameworkCore;
using Refacto.DotNet.Controllers.Database.Context;

namespace Refacto.DotNet.Controllers.Services.Impl;

public class OrderProcessingService
{
    private readonly ProductService _productService;
    private readonly AppDbContext _ctx;
    public OrderProcessingService(AppDbContext context, ProductService productService)
    {
        _ctx = context;
        _productService = productService;
    }

    public void ProcessOrder(long orderId)
    {
        var order = _ctx.Orders.Include(o => o.Items).SingleOrDefault(o => o.Id == orderId);
        foreach (var product in order.Items)
        {
            _productService.ProcessOrderedProduct(product);
        }
    }
}
