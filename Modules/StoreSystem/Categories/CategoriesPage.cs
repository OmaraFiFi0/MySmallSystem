namespace MySmallSystem.StoreSystem.Pages;

[PageAuthorize(typeof(CategoriesRow))]
public class CategoriesPage : Controller
{
    [Route("StoreSystem/Categories")]
    public ActionResult Index()
    {
        return this.GridPage<CategoriesRow>("@/StoreSystem/Categories/CategoriesPage");
    }
}