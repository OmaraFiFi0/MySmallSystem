using MyRow = MySmallSystem.Inventory.StockMovementRow;

namespace MySmallSystem.Inventory;

public interface IStockMovementDeleteHandler : IDeleteHandler<MyRow, DeleteRequest, DeleteResponse> { }

public class StockMovementDeleteHandler(IRequestContext context) :
    DeleteRequestHandler<MyRow, DeleteRequest, DeleteResponse>(context),
    IStockMovementDeleteHandler
{
}