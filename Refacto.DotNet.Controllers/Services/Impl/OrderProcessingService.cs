using Microsoft.EntityFrameworkCore;
using Refacto.DotNet.Controllers.Database.Context;

namespace Refacto.DotNet.Controllers.Services.Impl;

public class OrderProcessingService
{
    private readonly ProductService _productService;
    private readonly AppDbContext _context;
    public OrderProcessingService(AppDbContext context, ProductService productService)
    {
        _context = context;
        _productService = productService;
    }

    public void ProcessOrder(long orderId)
    {
        var order = _context.Orders
            .Include(order => order.Items)
            .SingleOrDefault(order => order.Id == orderId);
        foreach (var product in order.Items)
        {
            _productService.ProcessOrderedProduct(product);
        }
    }
}
