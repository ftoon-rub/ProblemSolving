namespace ProblemSolving.Features.P1_ReplaceIfElseWithStrategyDP.Solution
{
    public class StandardShippingStrategy : BaseShippingService
    {
        public override ShippingType ShippingType => ShippingType.Standard;
        protected override string BaseTrackingNumber => "STD";
        protected override int MaxWeightKg => 50;
        protected override decimal RatePerKg => 1.5m;
        protected override decimal VolumeSurchargeThresholdCm3 => 30000;
        protected override decimal VolumeSurcharge => 5m;
        protected override decimal FragileFee => 3m;
        protected override decimal InsuranceRate => 0.01m;
        protected override decimal PriorityDiscountFactor => 0.95m;
        protected override decimal ApplyTypeSpecificSurcharge(List<string> fees) => 0m; // No additional surcharge for standard shipping
        protected override DateTime SetDeliveryDate(ShippingRequest request)
        {
            DateTime deliveryDate = DateTime.Now.AddDays(5);
            if (request.SenderCountry != request.RecipientCountry)
                deliveryDate = deliveryDate.AddDays(3);

            return deliveryDate;
        }

        protected override string BuildNotes(ShippingRequest request)
        {
            return "Standard delivery, no rush.";
        }
    }
}
