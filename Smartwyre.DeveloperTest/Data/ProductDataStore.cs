using System.Collections.Generic;
using Smartwyre.DeveloperTest.Types;

namespace Smartwyre.DeveloperTest.Data;

public interface IProductDataStore
{
    IEnumerable<Product> GetProducts();
    Product GetProduct(string productIdentifier);
}

public class ProductDataStore : IProductDataStore
{
    private readonly Dictionary<string, Product> _products = new()
    {
        {
            "product-fixed-rate",
            new Product
            {
                Id = 1,
                Identifier = "product-fixed-rate",
                Price = 100m,
                Uom = "Each",
                SupportedIncentives = SupportedIncentiveType.FixedRateRebate
            }
        },
        {
            "product-amount-per-uom",
            new Product
            {
                Id = 2,
                Identifier = "product-amount-per-uom",
                Price = 25m,
                Uom = "Case",
                SupportedIncentives = SupportedIncentiveType.AmountPerUom
            }
        },
        {
            "product-fixed-cash",
            new Product
            {
                Id = 3,
                Identifier = "product-fixed-cash",
                Price = 50m,
                Uom = "Each",
                SupportedIncentives = SupportedIncentiveType.FixedCashAmount
            }
        },
        {
            "product-all-incentives",
            new Product
            {
                Id = 4,
                Identifier = "product-all-incentives",
                Price = 75m,
                Uom = "Each",
                SupportedIncentives = SupportedIncentiveType.FixedRateRebate
                    | SupportedIncentiveType.AmountPerUom
                    | SupportedIncentiveType.FixedCashAmount
            }
        }
    };

    public IEnumerable<Product> GetProducts() => _products.Values;

    public Product GetProduct(string productIdentifier)
    {
        _products.TryGetValue(productIdentifier, out var product);

        return product;
    }
}
