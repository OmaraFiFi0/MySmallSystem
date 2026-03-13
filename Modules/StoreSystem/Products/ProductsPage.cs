namespace MySmallSystem.StoreSystem.Pages;

[PageAuthorize(typeof(ProductsRow))]
public class ProductsPage : Controller
{
    [Route("StoreSystem/Products")]
    public ActionResult Index()
    {
        return this.GridPage<ProductsRow>("@/StoreSystem/Products/ProductsPage");
    }
}