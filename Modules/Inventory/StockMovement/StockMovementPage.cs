namespace MySmallSystem.Inventory.Pages;

[PageAuthorize(typeof(StockMovementRow))]
public class StockMovementPage : Controller
{
    [Route("Inventory/StockMovement")]
    public ActionResult Index()
    {
        return this.GridPage<StockMovementRow>("@/Inventory/StockMovement/StockMovementPage");
    }
}