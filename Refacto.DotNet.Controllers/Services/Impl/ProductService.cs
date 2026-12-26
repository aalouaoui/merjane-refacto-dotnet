using Microsoft.EntityFrameworkCore;
using Refacto.DotNet.Controllers.Database.Context;
using Refacto.DotNet.Controllers.Domain;
using Refacto.DotNet.Controllers.Entities;

namespace Refacto.DotNet.Controllers.Services.Impl;

public class ProductService
{
    private readonly INotificationService _ns;
    private readonly AppDbContext _ctx;

    public ProductService(INotificationService ns, AppDbContext ctx)
    {
        _ns = ns;
        _ctx = ctx;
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
                    _ctx.Entry(product).State = EntityState.Modified;
                break;
            case ProductDecision.AnnounceDelay:
                NotifyDelay(product.LeadTime, product);
                // We should return here to avoid calling SaveChanges twice
                // Because NotifyDelay already calls it
                return;
            case ProductDecision.SeasonNotStarted:
                _ns.SendOutOfStockNotification(product.Name);
                break;
            case ProductDecision.RestockTooLate:
                _ns.SendOutOfStockNotification(product.Name);
                product.Available = 0;
                break;
            case ProductDecision.NotifyExpiration:
                var expiryDate = product.ExpiryDate ?? throw new InvalidOperationException("Expirable product requires an expiry date");
                _ns.SendExpirationNotification(product.Name, expiryDate);
                product.Available = 0;
                break;
        }
        _ctx.SaveChanges();
    }

    public void NotifyDelay(int leadTime, Product p)
    {
        p.LeadTime = leadTime;
        _ = _ctx.SaveChanges();
        _ns.SendDelayNotification(leadTime, p.Name);
    }
}

