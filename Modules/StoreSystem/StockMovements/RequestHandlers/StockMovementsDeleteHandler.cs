using MyRow = MySmallSystem.StoreSystem.StockMovementsRow;

namespace MySmallSystem.StoreSystem;

public interface IStockMovementsDeleteHandler : IDeleteHandler<MyRow, DeleteRequest, DeleteResponse> { }

public class StockMovementsDeleteHandler(IRequestContext context) :
    DeleteRequestHandler<MyRow, DeleteRequest, DeleteResponse>(context),
    IStockMovementsDeleteHandler
{
}