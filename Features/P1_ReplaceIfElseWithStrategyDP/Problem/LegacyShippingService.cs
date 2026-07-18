namespace ProblemSolving.Features.P1_ReplaceIfElseWithStrategyDP.Problem
{
    // LEGACY CODE - handle with care (and refactor with Strategy + Template Method) :)
    public class LegacyShippingService : ILegacyShippingService
    {
        public ShippingResponse HandleShippingRequestV1(ShippingRequest request)
        {
            if (request.ShippingType == ShippingType.Standard)
            {
                // --- validate ---
                if (request.WeightKg <= 0)
                    throw new ArgumentException("Invalid weight");
                if (request.WeightKg > 50)
                    throw new ArgumentException("Standard shipping max weight is 50kg");
                if (string.IsNullOrEmpty(request.RecipientAddress))
                    throw new ArgumentException("Recipient address required");

                // --- base cost ---
                decimal baseCost = request.WeightKg * 1.5m;
                decimal volume = request.LengthCm * request.WidthCm * request.HeightCm;
                if (volume > 30000)
                    baseCost += 5m;

                // --- fees ---
                var fees = new List<string>();
                decimal totalCost = baseCost;

                if (request.IsFragile)
                {
                    totalCost += 3m;
                    fees.Add("Fragile handling: $3.00");
                }

                if (request.HasInsurance)
                {
                    decimal insuranceFee = request.DeclaredValue * 0.01m;
                    totalCost += insuranceFee;
                    fees.Add($"Insurance: ${insuranceFee:F2}");
                }

                if (request.IsPriorityCustomer)
                {
                    totalCost *= 0.95m; // 5% discount
                }

                // --- delivery date ---
                DateTime deliveryDate = DateTime.Now.AddDays(5);
                if (request.SenderCountry != request.RecipientCountry)
                    deliveryDate = deliveryDate.AddDays(3);

                // --- tracking number ---
                string trackingNumber = "STD-" + DateTime.Now.Ticks.ToString().Substring(10);

                return new ShippingResponse
                {
                    TrackingNumber = trackingNumber,
                    TotalCost = Math.Round(totalCost, 2),
                    EstimatedDeliveryDate = deliveryDate,
                    ShippingType = ShippingType.Standard,
                    AppliedFees = fees,
                    Notes = "Standard delivery, no rush."
                };
            }
            else if (request.ShippingType == ShippingType.Express)
            {
                // --- validate (copy-pasted from Standard, slightly different rules) ---
                if (request.WeightKg <= 0)
                    throw new ArgumentException("Invalid weight");
                if (request.WeightKg > 30)
                    throw new ArgumentException("Express shipping max weight is 30kg");
                if (string.IsNullOrEmpty(request.RecipientAddress))
                    throw new ArgumentException("Recipient address required");
                if (string.IsNullOrEmpty(request.SenderAddress))
                    throw new ArgumentException("Sender address required");

                // --- base cost ---
                decimal baseCost = request.WeightKg * 3.0m;
                decimal volume = request.LengthCm * request.WidthCm * request.HeightCm;
                if (volume > 20000)
                    baseCost += 8m;

                // --- fees ---
                var fees = new List<string>();
                decimal totalCost = baseCost + 10m; // express surcharge
                fees.Add("Express surcharge: $10.00");

                if (request.IsFragile)
                {
                    totalCost += 5m;
                    fees.Add("Fragile handling: $5.00");
                }

                if (request.HasInsurance)
                {
                    decimal insuranceFee = request.DeclaredValue * 0.015m;
                    totalCost += insuranceFee;
                    fees.Add($"Insurance: ${insuranceFee:F2}");
                }

                if (request.IsPriorityCustomer)
                {
                    totalCost *= 0.9m; // 10% discount for priority
                }

                // --- delivery date ---
                DateTime deliveryDate = DateTime.Now.AddDays(2);
                if (request.SenderCountry != request.RecipientCountry)
                    deliveryDate = deliveryDate.AddDays(1);

                string trackingNumber = "EXP-" + DateTime.Now.Ticks.ToString().Substring(10);

                return new ShippingResponse
                {
                    TrackingNumber = trackingNumber,
                    TotalCost = Math.Round(totalCost, 2),
                    EstimatedDeliveryDate = deliveryDate,
                    ShippingType = ShippingType.Express,
                    AppliedFees = fees,
                    Notes = "Express delivery - priority handling."
                };
            }
            else if (request.ShippingType == ShippingType.International)
            {
                // --- validate (copy-pasted again, with international-only rules bolted on) ---
                if (request.WeightKg <= 0)
                    throw new ArgumentException("Invalid weight");
                if (request.WeightKg > 100)
                    throw new ArgumentException("International shipping max weight is 100kg");
                if (string.IsNullOrEmpty(request.RecipientAddress))
                    throw new ArgumentException("Recipient address required");
                if (string.IsNullOrEmpty(request.CustomsDeclarationNumber))
                    throw new ArgumentException("Customs declaration required for international shipping");
                if (string.IsNullOrEmpty(request.RecipientCountry))
                    throw new ArgumentException("Recipient country required");

                // --- base cost ---
                decimal baseCost = request.WeightKg * 5.0m;
                decimal volume = request.LengthCm * request.WidthCm * request.HeightCm;
                if (volume > 40000)
                    baseCost += 15m;

                // --- fees ---
                var fees = new List<string>();
                decimal totalCost = baseCost + 25m; // customs processing fee
                fees.Add("Customs processing: $25.00");

                if (request.IsFragile)
                {
                    totalCost += 7m;
                    fees.Add("Fragile handling: $7.00");
                }

                if (request.HasInsurance)
                {
                    decimal insuranceFee = request.DeclaredValue * 0.02m;
                    totalCost += insuranceFee;
                    fees.Add($"Insurance: ${insuranceFee:F2}");
                }

                if (request.IsPriorityCustomer)
                {
                    totalCost *= 0.93m; // 7% discount for priority
                }

                // --- delivery date ---
                DateTime deliveryDate = DateTime.Now.AddDays(10);

                string trackingNumber = "INTL-" + DateTime.Now.Ticks.ToString().Substring(10);

                return new ShippingResponse
                {
                    TrackingNumber = trackingNumber,
                    TotalCost = Math.Round(totalCost, 2),
                    EstimatedDeliveryDate = deliveryDate,
                    ShippingType = ShippingType.International,
                    AppliedFees = fees,
                    Notes = $"International shipping, customs declaration #{request.CustomsDeclarationNumber}"
                };
            }
            else
            {
                throw new ArgumentException("Unknown shipping type: " + request.ShippingType);
            }
        }
        public ShippingResponse HandleShippingRequestV2(ShippingRequest request)
        {
            if (request.ShippingType == ShippingType.Standard)
            {
                return ProcessStandardShipping(request);
            }
            else if (request.ShippingType == ShippingType.Express)
            {
                return ProcessExpressShipping(request);
            }
            else if (request.ShippingType == ShippingType.International)
            {
                return ProcessInternationalShipping(request);
            }
            else
            {
                throw new ArgumentException("Unknown shipping type: " + request.ShippingType);
            }
        }

        private ShippingResponse ProcessStandardShipping(ShippingRequest request)
        {
            // --- validate ---
            if (request.WeightKg <= 0) 
                throw new ArgumentException("Invalid weight");
            if (request.WeightKg > 50) 
                throw new ArgumentException("Standard shipping max weight is 50kg");
            if (string.IsNullOrEmpty(request.RecipientAddress)) 
                throw new ArgumentException("Recipient address required");

            // --- base cost ---
            decimal baseCost = request.WeightKg * 1.5m;
            decimal volume = request.LengthCm * request.WidthCm * request.HeightCm;
            if (volume > 30000) 
                baseCost += 5m;

            // --- fees ---
            var fees = new List<string>();
            decimal totalCost = baseCost;

            if (request.IsFragile)
            {
                totalCost += 3m;
                fees.Add("Fragile handling: $3.00");
            }

            if (request.HasInsurance)
            {
                decimal insuranceFee = request.DeclaredValue * 0.01m;
                totalCost += insuranceFee;
                fees.Add($"Insurance: ${insuranceFee:F2}");
            }

            if (request.IsPriorityCustomer)
            {
                totalCost *= 0.95m; // 5% discount
            }

            // --- delivery date ---
            DateTime deliveryDate = DateTime.Now.AddDays(5);
            if (request.SenderCountry != request.RecipientCountry) 
                deliveryDate = deliveryDate.AddDays(3);

            // --- tracking number ---
            string trackingNumber = "STD-" + DateTime.Now.Ticks.ToString().Substring(10);

            return new ShippingResponse
            {
                TrackingNumber = trackingNumber,
                TotalCost = Math.Round(totalCost, 2),
                EstimatedDeliveryDate = deliveryDate,
                ShippingType = ShippingType.Standard,
                AppliedFees = fees,
                Notes = "Standard delivery, no rush."
            };
        }

        private ShippingResponse ProcessExpressShipping(ShippingRequest request)
        {
            // --- validate (copy-pasted from Standard, slightly different rules) ---
            if (request.WeightKg <= 0) 
                throw new ArgumentException("Invalid weight");
            if (request.WeightKg > 30) 
                throw new ArgumentException("Express shipping max weight is 30kg");
            if (string.IsNullOrEmpty(request.RecipientAddress)) 
                throw new ArgumentException("Recipient address required");
            if (string.IsNullOrEmpty(request.SenderAddress)) 
                throw new ArgumentException("Sender address required");

            // --- base cost ---
            decimal baseCost = request.WeightKg * 3.0m;
            decimal volume = request.LengthCm * request.WidthCm * request.HeightCm;
            if (volume > 20000) 
                baseCost += 8m;

            // --- fees ---
            var fees = new List<string>();
            decimal totalCost = baseCost + 10m; // express surcharge
            fees.Add("Express surcharge: $10.00");

            if (request.IsFragile)
            {
                totalCost += 5m;
                fees.Add("Fragile handling: $5.00");
            }

            if (request.HasInsurance)
            {
                decimal insuranceFee = request.DeclaredValue * 0.015m;
                totalCost += insuranceFee;
                fees.Add($"Insurance: ${insuranceFee:F2}");
            }

            if (request.IsPriorityCustomer)
            {
                totalCost *= 0.9m; // 10% discount for priority
            }

            // --- delivery date ---
            DateTime deliveryDate = DateTime.Now.AddDays(2);
            if (request.SenderCountry != request.RecipientCountry) 
                deliveryDate = deliveryDate.AddDays(1);

            string trackingNumber = "EXP-" + DateTime.Now.Ticks.ToString().Substring(10);

            return new ShippingResponse
            {
                TrackingNumber = trackingNumber,
                TotalCost = Math.Round(totalCost, 2),
                EstimatedDeliveryDate = deliveryDate,
                ShippingType = ShippingType.Express,
                AppliedFees = fees,
                Notes = "Express delivery - priority handling."
            };
        }

        private ShippingResponse ProcessInternationalShipping(ShippingRequest request)
        {
            // --- validate (copy-pasted again, with international-only rules bolted on) ---
            if (request.WeightKg <= 0) 
                throw new ArgumentException("Invalid weight");
            if (request.WeightKg > 100) 
                throw new ArgumentException("International shipping max weight is 100kg");
            if (string.IsNullOrEmpty(request.RecipientAddress)) 
                throw new ArgumentException("Recipient address required");
            if (string.IsNullOrEmpty(request.CustomsDeclarationNumber)) 
                throw new ArgumentException("Customs declaration required for international shipping");
            if (string.IsNullOrEmpty(request.RecipientCountry)) 
                throw new ArgumentException("Recipient country required");

            // --- base cost ---
            decimal baseCost = request.WeightKg * 5.0m;
            decimal volume = request.LengthCm * request.WidthCm * request.HeightCm;
            if (volume > 40000) 
                baseCost += 15m;

            // --- fees ---
            var fees = new List<string>();
            decimal totalCost = baseCost + 25m; // customs processing fee
            fees.Add("Customs processing: $25.00");

            if (request.IsFragile)
            {
                totalCost += 7m;
                fees.Add("Fragile handling: $7.00");
            }

            if (request.HasInsurance)
            {
                decimal insuranceFee = request.DeclaredValue * 0.02m;
                totalCost += insuranceFee;
                fees.Add($"Insurance: ${insuranceFee:F2}");
            }

            if (request.IsPriorityCustomer)
            {
                totalCost *= 0.93m; // 7% discount for priority
            }

            // --- delivery date ---
            DateTime deliveryDate = DateTime.Now.AddDays(10);

            string trackingNumber = "INTL-" + DateTime.Now.Ticks.ToString().Substring(10);

            return new ShippingResponse
            {
                TrackingNumber = trackingNumber,
                TotalCost = Math.Round(totalCost, 2),
                EstimatedDeliveryDate = deliveryDate,
                ShippingType = ShippingType.International,
                AppliedFees = fees,
                Notes = $"International shipping, customs declaration #{request.CustomsDeclarationNumber}"
            };
        }
    }
}
