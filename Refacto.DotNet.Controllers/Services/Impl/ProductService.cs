using Microsoft.EntityFrameworkCore;
using Refacto.DotNet.Controllers.Database.Context;
using Refacto.DotNet.Controllers.Domain;
using Refacto.DotNet.Controllers.Entities;

namespace Refacto.DotNet.Controllers.Services.Impl;

public class ProductService
{
    private readonly INotificationService _notificationService;
    private readonly AppDbContext _context;

    public ProductService(INotificationService notificationService, AppDbContext context)
    {
        _notificationService = notificationService;
        _context = context;
    }

    public void ProcessOrderedProduct(Product product)
    {
        var decision = ProductPolicy.Evaluate(product, DateTime.Now);
        switch (decision)
        {
            case ProductDecision.None:
                // return because we do nothing
                // So nothing to save
                return;
            case ProductDecision.SellOne:
                product.Available--;
                if (product.Type == "NORMAL")
                    _context.Entry(product).State = EntityState.Modified;
                break;
            case ProductDecision.AnnounceDelay:
                NotifyDelay(product.LeadTime, product);
                // We should return here to avoid calling SaveChanges twice
                // Because NotifyDelay already calls it
                return;
            case ProductDecision.SeasonNotStarted:
                _notificationService.SendOutOfStockNotification(product.Name);
                break;
            case ProductDecision.RestockTooLate:
                _notificationService.SendOutOfStockNotification(product.Name);
                product.Available = 0;
                break;
            case ProductDecision.NotifyExpiration:
                var expiryDate = product.ExpiryDate ?? throw new InvalidOperationException("Expirable product requires an expiry date");
                _notificationService.SendExpirationNotification(product.Name, expiryDate);
                product.Available = 0;
                break;
        }
        _context.SaveChanges();
    }

    public void NotifyDelay(int leadTime, Product product)
    {
        product.LeadTime = leadTime;
        _ = _context.SaveChanges();
        _notificationService.SendDelayNotification(leadTime, product.Name);
    }
}

