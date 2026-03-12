using MySmallSystem.Modules.Inventory.StockMovement;
using MyRow = MySmallSystem.Inventory.StockMovementRow;

namespace MySmallSystem.Inventory;

public interface IStockMovementSaveHandler : ISaveHandler<MyRow, SaveRequest<MyRow>, SaveResponse> { }

public class StockMovementSaveHandler(IRequestContext context) :
    SaveRequestHandler<MyRow, SaveRequest<MyRow>, SaveResponse>(context),
    IStockMovementSaveHandler
{

    protected override void ValidateRequest()
    {
        base.ValidateRequest();

        if (Row.Quantity <= 0)
            throw new ValidationError("Quantity must be greater than zero.");

        if(Row.MovementType == MovementTypeEnum.Out)
        {
            var prod = Connection.TryFirst<ProductRow>(ProductRow.Fields.ProductId == Row.ProductId.Value);
            if (prod == null)
                throw new ValidationError("Product not found.");
            if (prod.CurrentStock < Row.Quantity)
                throw new ValidationError($"Good Luck We Just Have {prod.CurrentStock}");
        }
    }

    protected override void AfterSave()
    {
        var ProductFiled = ProductRow.Fields;
        var product = Connection.TryFirst<ProductRow>(ProductFiled.ProductId == Row.ProductId.Value);

        if(product is not null)
        {
            if (Row.MovementType == MovementTypeEnum.In)
                product.CurrentStock += product.CurrentStock + Row.Quantity;
            else
                product.CurrentStock -= Row.Quantity;
        }

        using (var connection = Connection)
        {
            new ProductRow.UpdateHandler(context).Update(connection, product);
        }

    }
}