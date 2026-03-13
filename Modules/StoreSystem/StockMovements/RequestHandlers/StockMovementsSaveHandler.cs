using MyRow = MySmallSystem.StoreSystem.StockMovementsRow;

namespace MySmallSystem.StoreSystem;

public interface IStockMovementsSaveHandler : ISaveHandler<MyRow, SaveRequest<MyRow>, SaveResponse> { }

public class StockMovementsSaveHandler(IRequestContext context) :
    SaveRequestHandler<MyRow, SaveRequest<MyRow>, SaveResponse>(context),
    IStockMovementsSaveHandler
{


    protected override void ValidateRequest()
    {
        base.ValidateRequest();

        if (Row.Quantity <= 0)
            throw new ValidationError("Quantity must be greater than zero.");

        if (Row.MovementType == 2)
        {
            var prod = Connection.TryFirst<ProductsRow>(ProductsRow.Fields.ProductId == Row.ProductId.Value);
            if (prod == null)
                throw new ValidationError("Product not found.");
            if (prod.CurrentStock < Row.Quantity)
                throw new ValidationError($"Good Luck We Just Have {prod.CurrentStock}");
        }
    }

    protected override void AfterSave()
    {
        var ProductFiled = ProductsRow.Fields;
        var product = Connection.TryFirst<ProductsRow>(ProductFiled.ProductId == Row.ProductId.Value);

        if (product is not null)
        {
            if (Row.MovementType == 1)
                product.CurrentStock = product.CurrentStock + Row.Quantity;
            else
                product.CurrentStock = product.CurrentStock - Row.Quantity;
        }

        using (var connection = Connection)
        {
            new ProductsRow.UpdateHandler(context).Update(connection, product);
        }

    }
}

