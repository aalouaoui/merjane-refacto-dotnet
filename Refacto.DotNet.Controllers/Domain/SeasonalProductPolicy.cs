using Refacto.DotNet.Controllers.Entities;

namespace Refacto.DotNet.Controllers.Domain;

public enum SeasonalDecision
{
    SellOne,
    AnnounceDelay,
    SeasonNotStarted,
    RestockTooLate
}

public static class SeasonalProductPolicy
{
    public static SeasonalDecision Evaluate(Product product, DateTime now)
    {
        var isInSeason = now.Date > product.SeasonStartDate && now.Date < product.SeasonEndDate;
        if (isInSeason && product.Available > 0)
            return SeasonalDecision.SellOne;

        var restockDate = now.AddDays(product.LeadTime);

        if (restockDate > product.SeasonEndDate)
            return SeasonalDecision.RestockTooLate;

        if (product.SeasonStartDate > now)
            return SeasonalDecision.SeasonNotStarted;

        return SeasonalDecision.AnnounceDelay;
    }
}
