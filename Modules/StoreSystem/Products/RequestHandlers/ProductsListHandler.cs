using MyRow = MySmallSystem.StoreSystem.ProductsRow;

namespace MySmallSystem.StoreSystem;

public interface IProductsListHandler : IListHandler<MyRow, ListRequest, ListResponse<MyRow>> { }

public class ProductsListHandler(IRequestContext context) :
    ListRequestHandler<MyRow, ListRequest, ListResponse<MyRow>>(context),
    IProductsListHandler
{
}