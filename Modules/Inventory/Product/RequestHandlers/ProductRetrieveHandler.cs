using MyRow = MySmallSystem.Inventory.ProductRow;

namespace MySmallSystem.Inventory;

public interface IProductRetrieveHandler : IRetrieveHandler<MyRow, RetrieveRequest, RetrieveResponse<MyRow>> { }

public class ProductRetrieveHandler(IRequestContext context) :
    RetrieveRequestHandler<MyRow, RetrieveRequest, RetrieveResponse<MyRow>>(context),
    IProductRetrieveHandler
{
}