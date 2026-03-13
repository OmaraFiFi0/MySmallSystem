using Microsoft.AspNetCore.Mvc;
using Serenity.Data;
using Serenity.Services;
using System.Linq;
using MySmallSystem.StoreSystem;

namespace MySmallSystem.Modules.Common.Dashboard;

    [Route("Services/Inventory/Dashboard/[action]")]
    [ConnectionKey("Default"), ServiceAuthorize]
    public class DashboardEndpoint : ServiceEndpoint
    {
        public GetLowStockCountResponse GetLowStockCount(IDbConnection connection)
        {
            var count = connection.Count<ProductsRow>(new Criteria(ProductsRow.Fields.CurrentStock) < new Criteria(ProductsRow.Fields.MinimumStock));
            return new GetLowStockCountResponse { Count = count };
        }
    }

    public class GetLowStockCountResponse : ServiceResponse
    {
        public int Count { get; set; }
    }
