using Microsoft.AspNetCore.Mvc;
using ProblemSolving.Features.P1_ReplaceIfElseWithStrategyDP;
using ProblemSolving.Features.P1_ReplaceIfElseWithStrategyDP.Problem;
using ProblemSolving.Features.P1_ReplaceIfElseWithStrategyDP.Solution;
using ProblemSolving.Features.P2_BasicListDuplicateChecker;
using System.Diagnostics;

namespace ProblemSolving.Controllers
{
    [Route("api/[controller]/[action]")]
    [ApiController]
    public class ProblemSolvingController : ControllerBase
    {
        private readonly ILegacyShippingService _legacyShippingService;
        private readonly IShippingManagerService _shippingManagerService;
        private readonly IDuplicateCheckerService _duplicateCheckerService;

        public ProblemSolvingController(ILegacyShippingService legacyShippingService, IShippingManagerService shippingManagerService, IDuplicateCheckerService duplicateCheckerService)
        {
            _legacyShippingService = legacyShippingService;
            _shippingManagerService = shippingManagerService;
            _duplicateCheckerService = duplicateCheckerService;
        }
        #region Problem 1: Replace If-Else with Strategy Design Pattern
        [HttpPost]
        public IActionResult Problem1_ReplaceIfElseWithStrategyDP([FromBody] ShippingRequest request)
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
        public IActionResult Solution1_ReplaceIfElseWithStrategyDP([FromBody] ShippingRequest request)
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
        #endregion


        [HttpPost]
        public IActionResult Problem1_DuplicateItemsChecker([FromBody] ProductRequest request)
        {
            try
            {
                Stopwatch stopwatch = Stopwatch.StartNew();
                List<ProductDto> result = _duplicateCheckerService.GetDuplicateItemsV1(request);
                stopwatch.Stop();
                return Ok(new { TotalMicroseconds = stopwatch.Elapsed.TotalMicroseconds, Count = result.Count, Result = result });
            }
            catch (Exception ex)
            {
                return BadRequest(new { error = ex.Message });
            }
        }
        [HttpPost]
        public IActionResult Solution1_DuplicateItemsChecker([FromBody] ProductRequest request)
        {
            try
            {
                Stopwatch stopwatch = Stopwatch.StartNew();
                List<ProductDto> result = _duplicateCheckerService.GetDuplicateItemsV2(request);
                stopwatch.Stop();
                return Ok(new { TotalMicroseconds = stopwatch.Elapsed.TotalMicroseconds, Count = result.Count, Result = result });
            }
            catch (Exception ex)
            {
                return BadRequest(new { error = ex.Message });
            }
        }
    }
}
