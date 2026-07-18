namespace ProblemSolving.Features.P1_ReplaceIfElseWithStrategyDP.Solution
{
    public abstract class BaseShippingService : IShippingService
    {
        public abstract ShippingType ShippingType { get; }
        protected abstract string BaseTrackingNumber { get; }
        protected abstract int MaxWeightKg { get; }
        protected abstract decimal RatePerKg { get; }
        protected abstract decimal VolumeSurchargeThresholdCm3 { get; }
        protected abstract decimal VolumeSurcharge { get; }
        protected abstract decimal FragileFee { get; }
        protected abstract decimal InsuranceRate { get; }
        protected abstract decimal PriorityDiscountFactor { get; }
        protected abstract decimal ApplyTypeSpecificSurcharge(List<string> fees);
        protected abstract DateTime SetDeliveryDate(ShippingRequest request);
        protected abstract string BuildNotes(ShippingRequest request);
        public ShippingResponse HandleShippingRequest(ShippingRequest request)
        {
            ValidateRequest(request);
            (decimal volume, decimal baseCost) costResult = CalculateVolumeAndBaseCost(request);
            (List<string> Fees, decimal TotalCost) feesResult = CalculateFeesAndTotal(request, costResult.baseCost);
            DateTime deliveryDate = SetDeliveryDate(request);

            return new ShippingResponse
            {
                TrackingNumber = $"{BaseTrackingNumber}-{DateTime.Now.Ticks.ToString().Substring(10)}",
                TotalCost = Math.Round(feesResult.TotalCost, 2),
                EstimatedDeliveryDate = deliveryDate,
                ShippingType = ShippingType,
                AppliedFees = feesResult.Fees,
                Notes = BuildNotes(request)
            };
        }
        protected virtual void ValidateRequest(ShippingRequest request)
        {
            if (request.WeightKg <= 0)
                throw new ArgumentException("Invalid weight");
            if (request.WeightKg > MaxWeightKg)
                throw new ArgumentException($"{ShippingType.ToString()} shipping max weight is {MaxWeightKg}kg");
            if (string.IsNullOrEmpty(request.RecipientAddress))
                throw new ArgumentException("Recipient address required");

        }
        protected virtual (decimal Volume, decimal BaseCost) CalculateVolumeAndBaseCost(ShippingRequest request)
        {
            decimal baseCost = request.WeightKg * RatePerKg;
            decimal volume = request.LengthCm * request.WidthCm * request.HeightCm;
            if (volume > VolumeSurchargeThresholdCm3)
                baseCost += VolumeSurcharge;

            return (volume, baseCost);
        }
        private (List<string> Fees, decimal TotalCost) CalculateFeesAndTotal(ShippingRequest request, decimal baseCost)
        {
            var fees = new List<string>();
            decimal totalCost = baseCost + ApplyTypeSpecificSurcharge(fees);

            if (request.IsFragile)
            {
                totalCost += FragileFee;
                fees.Add($"Fragile handling: ${FragileFee:F2}");
            }

            if (request.HasInsurance)
            {
                decimal insuranceFee = request.DeclaredValue * InsuranceRate;
                totalCost += insuranceFee;
                fees.Add($"Insurance: ${insuranceFee:F2}");
            }

            if (request.IsPriorityCustomer)
            {
                totalCost *= PriorityDiscountFactor;
            }

            return (fees, totalCost);
        }
    }
}
