using MyRow = MySmallSystem.Inventory.ProductRow;

namespace MySmallSystem.Inventory;

public interface IProductDeleteHandler : IDeleteHandler<MyRow, DeleteRequest, DeleteResponse> { }

public class ProductDeleteHandler(IRequestContext context) :
    DeleteRequestHandler<MyRow, DeleteRequest, DeleteResponse>(context),
    IProductDeleteHandler
{
}