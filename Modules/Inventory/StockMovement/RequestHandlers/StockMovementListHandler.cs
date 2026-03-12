using MyRow = MySmallSystem.Inventory.StockMovementRow;

namespace MySmallSystem.Inventory;

public interface IStockMovementListHandler : IListHandler<MyRow, ListRequest, ListResponse<MyRow>> { }

public class StockMovementListHandler(IRequestContext context) :
    ListRequestHandler<MyRow, ListRequest, ListResponse<MyRow>>(context),
    IStockMovementListHandler
{
}