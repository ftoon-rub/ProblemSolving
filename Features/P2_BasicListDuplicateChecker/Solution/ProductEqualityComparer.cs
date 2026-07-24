using System.Drawing;

namespace ProblemSolving.Features.P2_BasicListDuplicateChecker.Solution
{
    public class ProductEqualityComparer : IEqualityComparer<ProductDto>
    {
        public bool Equals(ProductDto item1, ProductDto item2)
        {
            if (item1.Name == item2.Name &&
                    item1.Sku == item2.Sku &&
                    item1.Category == item2.Category &&
                    item1.Subcategory == item2.Subcategory &&
                    item1.Price == item2.Price &&
                    item1.Currency == item2.Currency &&
                    item1.Discount == item2.Discount &&
                    item1.Quantity == item2.Quantity &&
                    item1.Unit == item2.Unit &&
                    item1.Weight == item2.Weight &&
                    item1.WeightUnit == item2.WeightUnit &&
                    item1.Color == item2.Color &&
                    item1.Size == item2.Size &&
                    item1.Material == item2.Material &&
                    item1.Brand == item2.Brand &&
                    item1.Manufacturer == item2.Manufacturer &&
                    item1.CountryOfOrigin == item2.CountryOfOrigin &&
                    item1.WarehouseLocation == item2.WarehouseLocation &&
                    item1.InStock == item2.InStock &&
                    item1.IsActive == item2.IsActive &&
                    item1.IsFeatured == item2.IsFeatured &&
                    item1.IsOnSale == item2.IsOnSale &&
                    item1.Rating == item2.Rating &&
                    item1.ReviewCount == item2.ReviewCount &&
                    item1.Tags == item2.Tags &&
                    item1.CreatedBy == item2.CreatedBy &&
                    item1.CreatedAt == item2.CreatedAt &&
                    item1.UpdatedAt == item2.UpdatedAt &&
                    item1.ExpiryDate == item2.ExpiryDate &&
                    item1.Barcode == item2.Barcode &&
                    item1.SupplierId == item2.SupplierId &&
                    item1.SupplierName == item2.SupplierName &&
                    item1.LeadTimeDays == item2.LeadTimeDays &&
                    item1.MinOrderQty == item2.MinOrderQty &&
                    item1.MaxOrderQty == item2.MaxOrderQty &&
                    item1.TaxRate == item2.TaxRate &&
                    item1.ShippingCost == item2.ShippingCost &&
                    item1.Returnable == item2.Returnable &&
                    item1.WarrantyMonths == item2.WarrantyMonths &&
                    item1.Description == item2.Description &&
                    item1.Notes == item2.Notes &&
                    item1.Status == item2.Status
                   )
            {
                return true;

            }
            else
            {
                return false;
            }
        }
        public int GetHashCode(ProductDto obj)
        {
            return HashCode.Combine(obj.Name, obj.Sku, obj.Category, obj.Price, obj.Unit, obj.Weight, obj.Color, obj.Size);
        }

    }
}
