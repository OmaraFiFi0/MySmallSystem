using MyRow = MySmallSystem.Inventory.CategoryRow;

namespace MySmallSystem.Inventory;

public interface ICategoryListHandler : IListHandler<MyRow, ListRequest, ListResponse<MyRow>> { }

public class CategoryListHandler(IRequestContext context) :
    ListRequestHandler<MyRow, ListRequest, ListResponse<MyRow>>(context),
    ICategoryListHandler
{
}