using MySmallSystem.StoreSystem;
using Serenity.Data;
using Serenity.Services;
using System.Data;
using System.Linq;
namespace MySmallSystem.Modules.Common.AppServices.Models;

    public class LowStockProductsService : ServiceEndpoint
    {
        [HttpGet]
        public object List(IDbConnection connection)
        {
    
            var feed = ProductsRow.Fields;

            var products = connection.List<ProductsRow>()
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
