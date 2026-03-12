using MyRow = MySmallSystem.Inventory.ProductRow;

namespace MySmallSystem.Inventory;

public interface IProductListHandler : IListHandler<MyRow, ListRequest, ListResponse<MyRow>> { }

public class ProductListHandler(IRequestContext context) :
    ListRequestHandler<MyRow, ListRequest, ListResponse<MyRow>>(context),
    IProductListHandler
{
}