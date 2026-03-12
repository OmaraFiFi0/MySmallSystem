namespace MySmallSystem.Inventory.Pages
{
    [PageAuthorize(typeof(CategoryRow))]
    public class CategoryPage : Controller
    {
        [Route("Inventory/Category")]
        public ActionResult Index()
        {
            return this.GridPage<CategoryRow>("~/Modules/Inventory/Category/CategoryIndex.cshtml");
        }
    }
}