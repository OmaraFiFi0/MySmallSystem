using MyRow = MySmallSystem.StoreSystem.CategoriesRow;

namespace MySmallSystem.StoreSystem;

public interface ICategoriesDeleteHandler : IDeleteHandler<MyRow, DeleteRequest, DeleteResponse> { }

public class CategoriesDeleteHandler(IRequestContext context) :
    DeleteRequestHandler<MyRow, DeleteRequest, DeleteResponse>(context),
    ICategoriesDeleteHandler
{
}