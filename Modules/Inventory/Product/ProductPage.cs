namespace MySmallSystem.Inventory.Pages;

[PageAuthorize(typeof(ProductRow))]
public class ProductPage : Controller
{
    [Route("Inventory/Product")]
    public ActionResult Index()
    {
        return this.GridPage<ProductRow>("@/Inventory/Product/ProductPage");
    }
}