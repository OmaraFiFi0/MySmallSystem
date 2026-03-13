using MyRow = MySmallSystem.StoreSystem.CategoriesRow;

namespace MySmallSystem.StoreSystem;

public interface ICategoriesSaveHandler : ISaveHandler<MyRow, SaveRequest<MyRow>, SaveResponse> { }

public class CategoriesSaveHandler(IRequestContext context) :
    SaveRequestHandler<MyRow, SaveRequest<MyRow>, SaveResponse>(context),
    ICategoriesSaveHandler
{
}