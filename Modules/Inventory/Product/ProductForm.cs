namespace MySmallSystem.Inventory.Forms;

[FormScript("Inventory.Product")]
[BasedOnRow(typeof(ProductRow), CheckNames = true)]
public class ProductForm
{
    public string ProductCode { get; set; }
    public string ProductName { get; set; }

    [LookupEditor(typeof(CategoryRow))]
    public int CategoryId { get; set; }
    public int CurrentStock { get; set; }
    public int MinimumStock { get; set; }
    public decimal UnitPrice { get; set; }
    public bool IsActive { get; set; }
}