namespace ProblemSolving.Features.P2_BasicListDuplicateChecker
{
    public interface IDuplicateCheckerService
    {
        List<ProductDto> GetDuplicateItemsV2(ProductRequest request);
        List<ProductDto> GetDuplicateItemsV1(ProductRequest request);
    }
}
