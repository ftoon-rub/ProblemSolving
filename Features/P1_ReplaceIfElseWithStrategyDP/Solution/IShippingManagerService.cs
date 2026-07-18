namespace ProblemSolving.Features.P1_ReplaceIfElseWithStrategyDP.Solution
{
    public interface IShippingManagerService
    {
        ShippingResponse HandleShippingRequest(ShippingRequest request);
    }
}
