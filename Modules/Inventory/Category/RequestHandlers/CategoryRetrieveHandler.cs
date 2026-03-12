using MyRow = MySmallSystem.Inventory.CategoryRow;

namespace MySmallSystem.Inventory;

public interface ICategoryRetrieveHandler : IRetrieveHandler<MyRow, RetrieveRequest, RetrieveResponse<MyRow>> { }

public class CategoryRetrieveHandler(IRequestContext context) :
    RetrieveRequestHandler<MyRow, RetrieveRequest, RetrieveResponse<MyRow>>(context),
    ICategoryRetrieveHandler
{
}