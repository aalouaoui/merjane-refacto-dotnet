namespace Refacto.DotNet.Controllers.Domain;

public enum ProductDecision
{
    None,
    SellOne,
    AnnounceDelay,
    SeasonNotStarted,
    RestockTooLate,
    NotifyExpiration
}
