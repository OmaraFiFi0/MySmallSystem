using MyRow = MySmallSystem.StoreSystem.ProductsRow;

namespace MySmallSystem.StoreSystem;

public interface IProductsDeleteHandler : IDeleteHandler<MyRow, DeleteRequest, DeleteResponse> { }

public class ProductsDeleteHandler(IRequestContext context) :
    DeleteRequestHandler<MyRow, DeleteRequest, DeleteResponse>(context),
    IProductsDeleteHandler
{
}