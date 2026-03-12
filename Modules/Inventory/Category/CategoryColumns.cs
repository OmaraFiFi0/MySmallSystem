namespace MySmallSystem.Inventory.Columns;

[ColumnsScript("Inventory.Category")]
[BasedOnRow(typeof(CategoryRow), CheckNames = true)]
public class CategoryColumns
{
    [EditLink, DisplayName("Db.Shared.RecordId"), AlignRight]
    public int CategoryId { get; set; }
    [EditLink]
    public string CategoryName { get; set; }
    public bool IsActive { get; set; }
}