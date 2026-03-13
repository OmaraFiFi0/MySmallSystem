using MyRow = MySmallSystem.StoreSystem.StockMovementsRow;

namespace MySmallSystem.StoreSystem;

public interface IStockMovementsListHandler : IListHandler<MyRow, ListRequest, ListResponse<MyRow>> { }

public class StockMovementsListHandler(IRequestContext context) :
    ListRequestHandler<MyRow, ListRequest, ListResponse<MyRow>>(context),
    IStockMovementsListHandler
{
}