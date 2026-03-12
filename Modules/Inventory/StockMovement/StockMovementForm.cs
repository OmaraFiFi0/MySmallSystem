using MySmallSystem.Modules.Inventory.StockMovement;

namespace MySmallSystem.Inventory.Forms;

[FormScript("Inventory.StockMovement")]
[BasedOnRow(typeof(StockMovementRow), CheckNames = true)]
public class StockMovementForm
{
    public int ProductId { get; set; }
    [EnumEditor()]
    public MovementTypeEnum MovementType { get; set; }
    public int Quantity { get; set; }
    public DateTime MovementDate { get; set; }
    public string Notes { get; set; }
    [Hidden]
    public int InsertUserId { get; set; }
}