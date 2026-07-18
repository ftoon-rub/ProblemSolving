namespace ProblemSolving.Features.P1_ReplaceIfElseWithStrategyDP.Solution
{
    public class InternationalShippingStrategy : BaseShippingService
    {
        private readonly decimal _customsProcessingFee = 25m;
        public override ShippingType ShippingType => ShippingType.International;
        protected override string BaseTrackingNumber => "INTL";
        protected override int MaxWeightKg => 100;
        protected override decimal RatePerKg => 5.0m;
        protected override decimal VolumeSurchargeThresholdCm3 => 40000;
        protected override decimal VolumeSurcharge => 15m;

        protected override decimal FragileFee => 7m;

        protected override decimal InsuranceRate => 0.02m;

        protected override decimal PriorityDiscountFactor => 0.93m;

        protected override void ValidateRequest(ShippingRequest request)
        {
            base.ValidateRequest(request);
            if (string.IsNullOrEmpty(request.CustomsDeclarationNumber)) 
                throw new ArgumentException("Customs declaration required for international shipping");
            if (string.IsNullOrEmpty(request.RecipientCountry)) 
                throw new ArgumentException("Recipient country required");

        }
        protected override DateTime SetDeliveryDate(ShippingRequest request)
        {
            return DateTime.Now.AddDays(10);
        }

        protected override string BuildNotes(ShippingRequest request)
        {
            return $"International shipping, customs declaration #{request.CustomsDeclarationNumber}";
        }

        protected override decimal ApplyTypeSpecificSurcharge(List<string> fees)
        {
            fees.Add($"Customs processing: ${_customsProcessingFee:F2}");
            return _customsProcessingFee;
        }
    }
}
