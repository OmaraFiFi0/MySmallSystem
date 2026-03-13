using Serenity.Reporting;
using System.Data;
using System.Globalization;
using MyRow = MySmallSystem.StoreSystem.StockMovementsRow;

namespace MySmallSystem.StoreSystem.Endpoints;

[Route("Services/StoreSystem/StockMovements/[action]")]
[ConnectionKey(typeof(MyRow)), ServiceAuthorize(typeof(MyRow))]
public class StockMovementsEndpoint : ServiceEndpoint
{
    [HttpPost, AuthorizeCreate(typeof(MyRow))]
    public SaveResponse Create(IUnitOfWork uow, SaveRequest<MyRow> request,
        [FromServices] IStockMovementsSaveHandler handler)
    {
        request.Entity.InsertUserId = Convert.ToInt32(User.GetIdentifier());
        return handler.Create(uow, request);
    }

    [HttpPost, AuthorizeUpdate(typeof(MyRow))]
    public SaveResponse Update(IUnitOfWork uow, SaveRequest<MyRow> request,
        [FromServices] IStockMovementsSaveHandler handler)
    {
        if (!User.IsInRole("Admin"))
            throw new ValidationError("Only administrators can Update stock movements.");
        return handler.Update(uow, request);
    }
 
    [HttpPost, AuthorizeDelete(typeof(MyRow))]
    public DeleteResponse Delete(IUnitOfWork uow, DeleteRequest request,
        [FromServices] IStockMovementsDeleteHandler handler)
    {
        if (!User.IsInRole("Admin"))
            throw new ValidationError("Only administrators can delete stock movements.");
        return handler.Delete(uow, request);
    }

    [HttpPost, AuthorizeRetrieve(typeof(MyRow))]
    public RetrieveResponse<MyRow> Retrieve(IDbConnection connection, RetrieveRequest request,
        [FromServices] IStockMovementsRetrieveHandler handler)
    {
        return handler.Retrieve(connection, request);
    }

    [HttpPost, AuthorizeList(typeof(MyRow))]
    public ListResponse<MyRow> List(IDbConnection connection, ListRequest request,
        [FromServices] IStockMovementsListHandler handler)
    {
        return handler.List(connection, request);
    }

    [HttpPost, AuthorizeList(typeof(MyRow))]
    public FileContentResult ListExcel(IDbConnection connection, ListRequest request,
        [FromServices] IStockMovementsListHandler handler,
        [FromServices] IExcelExporter exporter)
    {
        var data = List(connection, request, handler).Entities;
        var bytes = exporter.Export(data, typeof(Columns.StockMovementsColumns), request.ExportColumns);
        return ExcelContentResult.Create(bytes, "StockMovementsList_" +
            DateTime.Now.ToString("yyyyMMdd_HHmmss", CultureInfo.InvariantCulture) + ".xlsx");
    }
}