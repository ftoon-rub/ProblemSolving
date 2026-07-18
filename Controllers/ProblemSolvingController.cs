using Microsoft.AspNetCore.Mvc;
using ProblemSolving.Features.P1_ReplaceIfElseWithStrategyDP;
using ProblemSolving.Features.P1_ReplaceIfElseWithStrategyDP.Problem;
using ProblemSolving.Features.P1_ReplaceIfElseWithStrategyDP.Solution;

namespace ProblemSolving.Controllers
{
    [Route("api/[controller]/[action]")]
    [ApiController]
    public class ProblemSolvingController : ControllerBase
    {
        private readonly ILegacyShippingService _legacyShippingService;
        private readonly IShippingManagerService _shippingManagerService;

        public ProblemSolvingController(ILegacyShippingService legacyShippingService, IShippingManagerService shippingManagerService)
        {
            _legacyShippingService = legacyShippingService;
            _shippingManagerService = shippingManagerService;
        }

        [HttpPost]
        public IActionResult P1_ReplaceIfElseWithStrategyDP([FromBody] ShippingRequest request)
        {
            try
            {
                var result = _legacyShippingService.HandleShippingRequestV2(request);
                return Ok(result);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { error = ex.Message });
            }
        }

        [HttpPost]
        public IActionResult S1_ReplaceIfElseWithStrategyDP([FromBody] ShippingRequest request)
        {
            try
            {
                var result = _shippingManagerService.HandleShippingRequest(request);
                return Ok(result);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { error = ex.Message });
            }
        }
    }
}
