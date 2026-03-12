using MyRow = MySmallSystem.Inventory.CategoryRow;

namespace MySmallSystem.Inventory;

public interface ICategorySaveHandler : ISaveHandler<MyRow, SaveRequest<MyRow>, SaveResponse> { }

public class CategorySaveHandler(IRequestContext context) :
    SaveRequestHandler<MyRow, SaveRequest<MyRow>, SaveResponse>(context),
    ICategorySaveHandler
{
}