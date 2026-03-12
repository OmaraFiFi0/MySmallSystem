using MyRow = MySmallSystem.Inventory.StockMovementRow;

namespace MySmallSystem.Inventory;

public interface IStockMovementRetrieveHandler : IRetrieveHandler<MyRow, RetrieveRequest, RetrieveResponse<MyRow>> { }

public class StockMovementRetrieveHandler(IRequestContext context) :
    RetrieveRequestHandler<MyRow, RetrieveRequest, RetrieveResponse<MyRow>>(context),
    IStockMovementRetrieveHandler
{
}