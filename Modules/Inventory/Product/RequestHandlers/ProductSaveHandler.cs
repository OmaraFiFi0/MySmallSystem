using MyRow = MySmallSystem.Inventory.ProductRow;

namespace MySmallSystem.Inventory;

public interface IProductSaveHandler : ISaveHandler<MyRow, SaveRequest<MyRow>, SaveResponse> { }

public class ProductSaveHandler(IRequestContext context) :
    SaveRequestHandler<MyRow, SaveRequest<MyRow>, SaveResponse>(context),
    IProductSaveHandler
{
}