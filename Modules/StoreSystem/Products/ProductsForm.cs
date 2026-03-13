namespace MySmallSystem.StoreSystem.Forms;

[FormScript("StoreSystem.Products")]
[BasedOnRow(typeof(ProductsRow), CheckNames = true)]
public class ProductsForm
{
    public string ProductCode { get; set; }
    public string ProductName { get; set; }

    [LookupEditor(typeof(CategoriesRow))]
    public int CategoryId { get; set; }
    public int CurrentStock { get; set; }
    public int MinimumStock { get; set; }
    public decimal UnitPrice { get; set; }
    public bool IsActive { get; set; }
}
