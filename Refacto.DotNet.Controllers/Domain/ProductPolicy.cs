using Refacto.DotNet.Controllers.Entities;

namespace Refacto.DotNet.Controllers.Domain;

public static class ProductPolicy
{
    public static ProductDecision Evaluate(Product product, DateTime now) => product.Type switch
    {
        "NORMAL" => EvaluateNormal(product),
        "SEASONAL" => SeasonalProductPolicy.Evaluate(product, now),
        "EXPIRABLE" => EvaluateExpirable(product, now),
        _ => ProductDecision.None
    };

    private static ProductDecision EvaluateNormal(Product product)
    {
        if (product.Available > 0)
            return ProductDecision.SellOne;
        return product.LeadTime > 0 ? ProductDecision.AnnounceDelay : ProductDecision.None;
    }

    private static ProductDecision EvaluateExpirable(Product product, DateTime now) =>
        product.Available > 0 && product.ExpiryDate > now.Date
            ? ProductDecision.SellOne
            : ProductDecision.NotifyExpiration;
}
