namespace MySmallSystem.StoreSystem.Pages;

[PageAuthorize(typeof(StockMovementsRow))]
public class StockMovementsPage : Controller
{
    [Route("StoreSystem/StockMovements")]
    public ActionResult Index()
    {
        return this.GridPage<StockMovementsRow>("@/StoreSystem/StockMovements/StockMovementsPage");
    }
}