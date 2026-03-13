namespace MySmallSystem.StoreSystem.Forms;

[FormScript("StoreSystem.Categories")]
[BasedOnRow(typeof(CategoriesRow), CheckNames = true)]
public class CategoriesForm
{
    public string CategoryName { get; set; }
    public bool IsActive { get; set; }
}