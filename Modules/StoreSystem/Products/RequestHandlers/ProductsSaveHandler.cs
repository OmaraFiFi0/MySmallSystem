using MyRow = MySmallSystem.StoreSystem.ProductsRow;

namespace MySmallSystem.StoreSystem;

public interface IProductsSaveHandler : ISaveHandler<MyRow, SaveRequest<MyRow>, SaveResponse> { }

public class ProductsSaveHandler(IRequestContext context) :
    SaveRequestHandler<MyRow, SaveRequest<MyRow>, SaveResponse>(context),
    IProductsSaveHandler
{
}