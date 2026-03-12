using Serenity.Data;
using Serenity.Services;
using MySmallSystem.Inventory;
using System.Data;
using System.Linq;

namespace MySmallSystem.Common.Services
{
    public class LowStockProductsService : ServiceEndpoint
    {
        [HttpGet]
        public object List(IDbConnection connection)
        {
    
            var feed = ProductRow.Fields;

            var products = connection.List<ProductRow>()
                .Where(x => x.CurrentStock < x.MinimumStock)
                .ToList();
            return new
            {
                Count = products.Count,
                Products = products.Select(p => new
                {
                    p.ProductName,
                    p.CurrentStock,
                    p.MinimumStock
                })
            };
        }
    }
}