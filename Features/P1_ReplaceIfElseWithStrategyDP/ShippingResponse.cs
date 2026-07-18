namespace ProblemSolving.Features.P1_ReplaceIfElseWithStrategyDP
{
    public class ShippingResponse
    {
        public string TrackingNumber { get; set; } = string.Empty;
        public decimal TotalCost { get; set; }
        public DateTime EstimatedDeliveryDate { get; set; }
        public ShippingType ShippingType { get; set; }
        public List<string> AppliedFees { get; set; } = new();
        public string Notes { get; set; } = string.Empty;
    }
}
