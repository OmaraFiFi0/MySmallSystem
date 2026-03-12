namespace MySmallSystem.Inventory.Columns;

[ColumnsScript("Inventory.StockMovement")]
[BasedOnRow(typeof(StockMovementRow), CheckNames = true)]
public class StockMovementColumns
{
    [EditLink, DisplayName("Db.Shared.RecordId"), AlignRight]
    public int MovementId { get; set; }
    public string ProductName { get; set; }

    [DisplayName("Movement Type")]
    public string MovementType { get; set; }
    public int Quantity { get; set; }
    public DateTime MovementDate { get; set; }
    [EditLink]
    public string Notes { get; set; }
    public string InsertUserName { get; set; }
}