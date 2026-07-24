using ProblemSolving.Features.P2_BasicListDuplicateChecker.Problem;
using ProblemSolving.Features.P2_BasicListDuplicateChecker.Solution;

namespace ProblemSolving.Features.P2_BasicListDuplicateChecker
{
    public class DuplicateCheckerService : IDuplicateCheckerService
    {
        public List<ProductDto> GetDuplicateItemsV2(ProductRequest request)
        {
            var seen = new HashSet<ProductDto>(new ProductEqualityComparer());
            var duplicates = new List<ProductDto>();

            foreach (var product in request.Products)
            {
                if (!seen.Add(product)) // Add returns false if already present
                {
                    duplicates.Add(product);
                }
            }
            return duplicates;
        }
        public List<ProductDto> GetDuplicateItemsV1(ProductRequest request)
        {
            var duplicateItems = new List<ProductDto>();
            for (int i = 0; i < request.Products.Count; i++)
            {
                for (int j = i + 1; j < request.Products.Count; j++)
                {
                    if (request.Products[i].IsEqual(request.Products[j]))
                    {
                        duplicateItems.Add(request.Products[i]);
                        break;
                    }
                }
            }
            return duplicateItems;
        }
    }
}
