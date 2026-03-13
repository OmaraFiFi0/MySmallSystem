namespace MySmallSystem.StoreSystem.Columns;

[ColumnsScript("StoreSystem.Categories")]
[BasedOnRow(typeof(CategoriesRow), CheckNames = true)]
public class CategoriesColumns
{
    [EditLink, DisplayName("Db.Shared.RecordId"), AlignRight]
    public int CategoryId { get; set; }
    [EditLink]
    public string CategoryName { get; set; }
    public bool IsActive { get; set; }
}