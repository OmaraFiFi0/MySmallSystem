using Serenity.Reporting;
using System.Data;
using System.Globalization;
using MyRow = MySmallSystem.Inventory.StockMovementRow;

namespace MySmallSystem.Inventory.Endpoints;

[Route("Services/Inventory/StockMovement/[action]")]
[ConnectionKey(typeof(MyRow)), ServiceAuthorize(typeof(MyRow))]
public class StockMovementEndpoint : ServiceEndpoint
{
    [HttpPost, AuthorizeCreate(typeof(MyRow))]
    public SaveResponse Create(IUnitOfWork uow, SaveRequest<MyRow> request,
        [FromServices] IStockMovementSaveHandler handler)
    {
        request.Entity.InsertUserId = Convert.ToInt32(User.GetIdentifier());
        return handler.Create(uow, request);
    }
    [HttpPost, AuthorizeUpdate(typeof(MyRow))]
    public SaveResponse Update(IUnitOfWork uow, SaveRequest<MyRow> request,
        [FromServices] IStockMovementSaveHandler handler)
    {
        if (!User.IsInRole("Admin"))
            throw new ValidationError("Only administrators can Update stock movements.");
        return handler.Update(uow, request);
    }
 
    [HttpPost, AuthorizeDelete(typeof(MyRow))]
    public DeleteResponse Delete(IUnitOfWork uow, DeleteRequest request,
        [FromServices] IStockMovementDeleteHandler handler)
    {
        if (!User.IsInRole("Admin")) 
            throw new ValidationError("Only administrators can delete stock movements.");
        return handler.Delete(uow, request);
    }

    [HttpPost, AuthorizeRetrieve(typeof(MyRow))]
    public RetrieveResponse<MyRow> Retrieve(IDbConnection connection, RetrieveRequest request,
        [FromServices] IStockMovementRetrieveHandler handler)
    {
        return handler.Retrieve(connection, request);
    }

    [HttpPost, AuthorizeList(typeof(MyRow))]
    public ListResponse<MyRow> List(IDbConnection connection, ListRequest request,
        [FromServices] IStockMovementListHandler handler)
    {
        return handler.List(connection, request);
    }

    [HttpPost, AuthorizeList(typeof(MyRow))]
    public FileContentResult ListExcel(IDbConnection connection, ListRequest request,
        [FromServices] IStockMovementListHandler handler,
        [FromServices] IExcelExporter exporter)
    {
        var data = List(connection, request, handler).Entities;
        var bytes = exporter.Export(data, typeof(Columns.StockMovementColumns), request.ExportColumns);
        return ExcelContentResult.Create(bytes, "StockMovementList_" +
            DateTime.Now.ToString("yyyyMMdd_HHmmss", CultureInfo.InvariantCulture) + ".xlsx");
    }
}