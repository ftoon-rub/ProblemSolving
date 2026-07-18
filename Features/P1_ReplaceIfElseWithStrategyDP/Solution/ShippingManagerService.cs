namespace ProblemSolving.Features.P1_ReplaceIfElseWithStrategyDP.Solution
{
    public class ShippingManagerService : IShippingManagerService
    {
        private readonly IDictionary<ShippingType, IShippingService> _shippingServices;

        public ShippingManagerService(IEnumerable<IShippingService> shippingServices)
        {
            _shippingServices = shippingServices.ToDictionary(i => i.ShippingType);
        }
        public ShippingResponse HandleShippingRequest(ShippingRequest request)
        {
            IShippingService shippingService = GetShippingService(request.ShippingType);
            return shippingService.HandleShippingRequest(request);
        }
        private IShippingService GetShippingService(ShippingType shippingType)
        {
            if (_shippingServices.TryGetValue(shippingType, out var service))
            {
                return service;
            }
            throw new ArgumentException($"No shipping service found for type {shippingType}");
        }
    }
}
