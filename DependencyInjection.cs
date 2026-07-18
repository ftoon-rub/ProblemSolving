using ProblemSolving.Features.P1_ReplaceIfElseWithStrategyDP.Problem;
using ProblemSolving.Features.P1_ReplaceIfElseWithStrategyDP.Solution;

namespace ProblemSolving
{
    public static class DependencyInjection
    {
        public static void AddCustomServices(this IServiceCollection service)
        {
            // Register the shipping strategies and the legacy service
            service.AddScoped<ILegacyShippingService, LegacyShippingService>();

            service.AddScoped<IShippingManagerService, ShippingManagerService>();
            service.AddScoped<IShippingService, StandardShippingStrategy>();
            service.AddScoped<IShippingService, ExpressShippingStrategy>();
            service.AddScoped<IShippingService, InternationalShippingStrategy>();
            //
        }
    }
}
