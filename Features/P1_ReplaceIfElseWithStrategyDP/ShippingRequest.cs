namespace ProblemSolving.Features.P1_ReplaceIfElseWithStrategyDP
{
    // This is the "big request" - it carries fields needed by ALL shipping types,
    // even though not every type uses every field (classic legacy smell).
    public class ShippingRequest
    {
        // "Standard", "Express", "International" -> drives the if/else in the service
        public ShippingType ShippingType { get; set; }

        public string SenderName { get; set; } = string.Empty;
        public string SenderAddress { get; set; } = string.Empty;
        public string SenderCity { get; set; } = string.Empty;
        public string SenderCountry { get; set; } = string.Empty;

        public string RecipientName { get; set; } = string.Empty;
        public string RecipientAddress { get; set; } = string.Empty;
        public string RecipientCity { get; set; } = string.Empty;
        public string RecipientCountry { get; set; } = string.Empty;

        public decimal WeightKg { get; set; }
        public decimal LengthCm { get; set; }
        public decimal WidthCm { get; set; }
        public decimal HeightCm { get; set; }

        public bool IsFragile { get; set; }
        public bool HasInsurance { get; set; }
        public decimal DeclaredValue { get; set; }

        public string CustomerId { get; set; } = string.Empty;
        public bool IsPriorityCustomer { get; set; }
        public string PaymentMethod { get; set; } = string.Empty;

        // Only relevant for International, but sits on the shared model anyway
        public string? CustomsDeclarationNumber { get; set; }
    }
}
