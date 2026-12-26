using Microsoft.EntityFrameworkCore;
using Refacto.DotNet.Controllers.Database.Context;
using Refacto.DotNet.Controllers.Domain;
using Refacto.DotNet.Controllers.Entities;

namespace Refacto.DotNet.Controllers.Services.Impl
{
    public class ProductService
    {
        private readonly INotificationService _ns;
        private readonly AppDbContext _ctx;

        public ProductService(INotificationService ns, AppDbContext ctx)
        {
            _ns = ns;
            _ctx = ctx;
        }

        public void ProcessOrderedProduct(Product p)
        {
            if (p.Type == "NORMAL")
            {
                if (p.Available > 0)
                {
                    p.Available -= 1;
                    _ctx.Entry(p).State = EntityState.Modified;
                    _ = _ctx.SaveChanges();

                }
                else
                {
                    int leadTime = p.LeadTime;
                    if (leadTime > 0)
                    {
                        NotifyDelay(leadTime, p);
                    }
                }
            }
            else if (p.Type == "SEASONAL")
            {
                HandleSeasonalProduct(p);
            }
            else if (p.Type == "EXPIRABLE")
            {
                if (p.Available > 0 && p.ExpiryDate > DateTime.Now.Date)
                {
                    p.Available -= 1;
                    _ = _ctx.SaveChanges();
                }
                else
                {
                    HandleExpiredProduct(p);
                }
            }
        }

        public void NotifyDelay(int leadTime, Product p)
        {
            p.LeadTime = leadTime;
            _ = _ctx.SaveChanges();
            _ns.SendDelayNotification(leadTime, p.Name);
        }

        public void HandleSeasonalProduct(Product product)
        {
            var decision = SeasonalProductPolicy.Evaluate(product, DateTime.Now);
            switch (decision)
            {
                case SeasonalDecision.SellOne:
                    product.Available--;
                    break;
                case SeasonalDecision.AnnounceDelay:
                    NotifyDelay(product.LeadTime, product);
                    break;
                case SeasonalDecision.SeasonNotStarted:
                    _ns.SendOutOfStockNotification(product.Name);
                    break;
                case SeasonalDecision.RestockTooLate:
                    _ns.SendOutOfStockNotification(product.Name);
                    product.Available = 0;
                    break;
                default:
                    throw new InvalidOperationException($"Unknown seasonal decision: {decision}");
            }
            _ctx.SaveChanges();
        }

        public void HandleExpiredProduct(Product p)
        {
            if (p.Available > 0 && p.ExpiryDate > DateTime.Now)
            {
                p.Available -= 1;
                _ = _ctx.SaveChanges();
            }
            else
            {
                _ns.SendExpirationNotification(p.Name, (DateTime)p.ExpiryDate);
                p.Available = 0;
                _ = _ctx.SaveChanges();
            }
        }
    }
}
