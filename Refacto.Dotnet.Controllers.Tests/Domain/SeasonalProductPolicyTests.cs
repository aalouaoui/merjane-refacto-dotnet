using Refacto.DotNet.Controllers.Domain;
using Refacto.DotNet.Controllers.Entities;

namespace Refacto.Dotnet.Controllers.Tests.Domain;

public class SeasonalProductPolicyTests
{
    [Theory]
    [InlineData(10, -5, 2, ProductDecision.SellOne)]
    [InlineData(0, -5, 2, ProductDecision.AnnounceDelay)]
    [InlineData(0, -5, 5, ProductDecision.AnnounceDelay)]
    [InlineData(0, -5, 6, ProductDecision.RestockTooLate)]
    [InlineData(10, 2, 1, ProductDecision.SeasonNotStarted)]
    [InlineData(10, 2, 6, ProductDecision.RestockTooLate)]
    public void Evaluate_ShouldReturnExpectedDecision(int available, int seasonStartOffset, int leadTime, ProductDecision expected)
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
