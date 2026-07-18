namespace ProblemSolving.Features.P1_ReplaceIfElseWithStrategyDP.Solution
{
    public interface IShippingService
    {
        ShippingType ShippingType { get; }
        ShippingResponse HandleShippingRequest(ShippingRequest request);
    }
}
