using Refacto.DotNet.Controllers.Entities;

namespace Refacto.DotNet.Controllers.Domain;

public static class SeasonalProductPolicy
{
    public static ProductDecision Evaluate(Product product, DateTime now)
    {
        var isInSeason = now.Date > product.SeasonStartDate && now.Date < product.SeasonEndDate;
        if (isInSeason && product.Available > 0)
            return ProductDecision.SellOne;

        var restockDate = now.AddDays(product.LeadTime);

        if (restockDate > product.SeasonEndDate)
            return ProductDecision.RestockTooLate;

        if (product.SeasonStartDate > now)
            return ProductDecision.SeasonNotStarted;

        return ProductDecision.AnnounceDelay;
    }
}
