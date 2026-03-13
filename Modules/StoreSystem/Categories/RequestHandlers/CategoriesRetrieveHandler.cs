using MyRow = MySmallSystem.StoreSystem.CategoriesRow;

namespace MySmallSystem.StoreSystem;

public interface ICategoriesRetrieveHandler : IRetrieveHandler<MyRow, RetrieveRequest, RetrieveResponse<MyRow>> { }

public class CategoriesRetrieveHandler(IRequestContext context) :
    RetrieveRequestHandler<MyRow, RetrieveRequest, RetrieveResponse<MyRow>>(context),
    ICategoriesRetrieveHandler
{
}