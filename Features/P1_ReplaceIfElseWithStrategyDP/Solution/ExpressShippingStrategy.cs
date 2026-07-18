namespace ProblemSolving.Features.P1_ReplaceIfElseWithStrategyDP.Solution
{
    public class ExpressShippingStrategy : BaseShippingService
    {
        private readonly decimal _expressSurcharge = 10m;
        public override ShippingType ShippingType => ShippingType.Express;
        protected override string BaseTrackingNumber => "EXP";
        protected override int MaxWeightKg => 30;
        protected override decimal RatePerKg => 3.0m;
        protected override decimal VolumeSurchargeThresholdCm3 => 20000;
        protected override decimal VolumeSurcharge => 8m;
        protected override decimal FragileFee => 5m;
        protected override decimal InsuranceRate => 0.015m;
        protected override decimal PriorityDiscountFactor => 0.9m;

        protected override void ValidateRequest(ShippingRequest request)
        {
            base.ValidateRequest(request);

            if (string.IsNullOrEmpty(request.SenderAddress)) 
                throw new ArgumentException("Sender address required");
        }

        protected override DateTime SetDeliveryDate(ShippingRequest request)
        {
            DateTime deliveryDate = DateTime.Now.AddDays(2);
            if (request.SenderCountry != request.RecipientCountry)
                deliveryDate = deliveryDate.AddDays(1);

            return deliveryDate;
        }
        protected override string BuildNotes(ShippingRequest request)
        {
            return "Express delivery - priority handling.";
        }

        protected override decimal ApplyTypeSpecificSurcharge(List<string> fees)
        {
            fees.Add($"Express surcharge: ${_expressSurcharge:F2}");
            return _expressSurcharge;
        }
    }
}
