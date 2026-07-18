namespace ProblemSolving.Features.P1_ReplaceIfElseWithStrategyDP.Problem
{
    public interface ILegacyShippingService
    {
        ShippingResponse HandleShippingRequestV1(ShippingRequest request);
        ShippingResponse HandleShippingRequestV2(ShippingRequest request);
    }
}
