using Refacto.DotNet.Controllers.Domain;
using Refacto.DotNet.Controllers.Entities;

namespace Refacto.Dotnet.Controllers.Tests.Domain;

public class SeasonalProductPolicyTests
{
    [Theory]
    [InlineData(10, -5, 2, SeasonalDecision.SellOne)]
    [InlineData(0, -5, 2, SeasonalDecision.AnnounceDelay)]
    [InlineData(0, -5, 5, SeasonalDecision.AnnounceDelay)]
    [InlineData(0, -5, 6, SeasonalDecision.RestockTooLate)]
    [InlineData(10, 2, 1, SeasonalDecision.SeasonNotStarted)]
    [InlineData(10, 2, 6, SeasonalDecision.RestockTooLate)]
    public void Evaluate_ShouldReturnExpectedDecision(int available, int seasonStartOffset, int leadTime, SeasonalDecision expected)
    {
        var now = new DateTime(2026, 6, 6, 12, 0, 0);
        var product = new Product
        {
            Type = "SEASONAL",
            Available = available,
            LeadTime = leadTime,
            SeasonStartDate = now.AddDays(seasonStartOffset),
            SeasonEndDate = now.AddDays(5)
        };

        var result = SeasonalProductPolicy.Evaluate(product, now);

        Assert.Equal(expected, result);
    }
}
