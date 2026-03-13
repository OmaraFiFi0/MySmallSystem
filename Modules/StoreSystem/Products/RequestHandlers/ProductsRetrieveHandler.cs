using MyRow = MySmallSystem.StoreSystem.ProductsRow;

namespace MySmallSystem.StoreSystem;

public interface IProductsRetrieveHandler : IRetrieveHandler<MyRow, RetrieveRequest, RetrieveResponse<MyRow>> { }

public class ProductsRetrieveHandler(IRequestContext context) :
    RetrieveRequestHandler<MyRow, RetrieveRequest, RetrieveResponse<MyRow>>(context),
    IProductsRetrieveHandler
{
}