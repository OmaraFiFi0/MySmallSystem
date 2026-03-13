using MyRow = MySmallSystem.StoreSystem.StockMovementsRow;

namespace MySmallSystem.StoreSystem;

public interface IStockMovementsRetrieveHandler : IRetrieveHandler<MyRow, RetrieveRequest, RetrieveResponse<MyRow>> { }

public class StockMovementsRetrieveHandler(IRequestContext context) :
    RetrieveRequestHandler<MyRow, RetrieveRequest, RetrieveResponse<MyRow>>(context),
    IStockMovementsRetrieveHandler
{
}