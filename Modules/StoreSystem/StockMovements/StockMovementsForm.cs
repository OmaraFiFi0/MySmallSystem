
namespace MySmallSystem.StoreSystem.Forms;

[FormScript("StoreSystem.StockMovements")]
[BasedOnRow(typeof(StockMovementsRow), CheckNames = true)]
public class StockMovementsForm
{
    public int ProductId { get; set; }
    [EnumEditor()]
    public int MovementType { get; set; }
    public int Quantity { get; set; }
    public DateTime MovementDate { get; set; }
    public string Notes { get; set; }
    [Hidden]
    public int InsertUserId { get; set; }
}
