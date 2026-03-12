using MyRow = MySmallSystem.Inventory.CategoryRow;

namespace MySmallSystem.Inventory;

public interface ICategoryDeleteHandler : IDeleteHandler<MyRow, DeleteRequest, DeleteResponse> { }

public class CategoryDeleteHandler(IRequestContext context) :
    DeleteRequestHandler<MyRow, DeleteRequest, DeleteResponse>(context),
    ICategoryDeleteHandler
{
}