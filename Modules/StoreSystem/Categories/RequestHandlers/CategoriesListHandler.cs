using MyRow = MySmallSystem.StoreSystem.CategoriesRow;

namespace MySmallSystem.StoreSystem;

public interface ICategoriesListHandler : IListHandler<MyRow, ListRequest, ListResponse<MyRow>> { }

public class CategoriesListHandler(IRequestContext context) :
    ListRequestHandler<MyRow, ListRequest, ListResponse<MyRow>>(context),
    ICategoriesListHandler
{
}