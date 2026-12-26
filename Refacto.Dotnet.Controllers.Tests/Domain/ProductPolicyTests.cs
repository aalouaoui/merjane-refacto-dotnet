using System.Diagnostics.CodeAnalysis;
using Refacto.DotNet.Controllers.Domain;
using Refacto.DotNet.Controllers.Entities;

namespace Refacto.Dotnet.Controllers.Tests.Domain;

public class ProductPolicyTests
{
    [Theory]
    [InlineData(10, 5, ProductDecision.SellOne)]
    [InlineData(1, 0, ProductDecision.SellOne)]
    [InlineData(0, 5, ProductDecision.AnnounceDelay)]
    [InlineData(0, 0, ProductDecision.None)]
    public void Evaluate_NormalProduct_ShouldReturnExpectedDecision(int available, int leadTime, ProductDecision expected)
    {
        var product = new Product
        {
            Type = "NORMAL",
            Available = available,
            LeadTime = leadTime
        };

        var result = ProductPolicy.Evaluate(product, DateTime.Now);

        Assert.Equal(expected, result);
    }
   [Theory]
    [InlineData(10, 1, ProductDecision.SellOne)]
    [InlineData(10, -1, ProductDecision.NotifyExpiration)]
    [InlineData(10, 0, ProductDecision.NotifyExpiration)]
    [InlineData(0, 5, ProductDecision.NotifyExpiration)]
    public void Evaluate_ExpirableProduct_ShouldReturnExpectedDecision(int available, int expiryOffset, ProductDecision expected)
    {
        var now = DateTime.Now;
        var product = new Product
        {
            Type = "EXPIRABLE",
            Available = available,
            ExpiryDate = now.Date.AddDays(expiryOffset)
        };

        var result = ProductPolicy.Evaluate(product, now);

        Assert.Equal(expected, result);
    }
}
