using ProblemSolving.Features.P1_ReplaceIfElseWithStrategyDP.Problem;
using ProblemSolving.Features.P1_ReplaceIfElseWithStrategyDP.Solution;
using ProblemSolving.Features.P2_BasicListDuplicateChecker;

namespace ProblemSolving
{
    public static class DependencyInjection
    {
        public static void AddCustomServices(this IServiceCollection service)
        {
            #region Register the shipping strategies and the legacy service
            service.AddScoped<ILegacyShippingService, LegacyShippingService>();

            service.AddScoped<IShippingManagerService, ShippingManagerService>();
            service.AddScoped<IShippingService, StandardShippingStrategy>();
            service.AddScoped<IShippingService, ExpressShippingStrategy>();
            service.AddScoped<IShippingService, InternationalShippingStrategy>();
            #endregion
            service.AddScoped<IDuplicateCheckerService, DuplicateCheckerService>();
        }
    }
}
