namespace MySmallSystem.Inventory.Columns;

[ColumnsScript("Inventory.Product")]
[BasedOnRow(typeof(ProductRow), CheckNames = true)]
public class ProductColumns
{
    [EditLink, DisplayName("Db.Shared.RecordId"), AlignRight]
    public int ProductId { get; set; }
    [EditLink]
    public string ProductCode { get; set; }
    public string ProductName { get; set; }
    public string CategoryName { get; set; }
    public int CurrentStock { get; set; }

    [DisplayName("Stock Status")]
    public string StockStatus { get; set; }
    public int MinimumStock { get; set; }
    public decimal UnitPrice { get; set; }
    public bool IsActive { get; set; }
}