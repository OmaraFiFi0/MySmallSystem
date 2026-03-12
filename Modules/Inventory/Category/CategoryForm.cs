namespace MySmallSystem.Inventory.Forms;

[FormScript("Inventory.Category")]
[BasedOnRow(typeof(CategoryRow), CheckNames = true)]
public class CategoryForm
{
    public string CategoryName { get; set; }
    public bool IsActive { get; set; }
}