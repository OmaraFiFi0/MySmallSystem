namespace MySmallSystem.Modules.Inventory.StockMovement;


[EnumKey("Inventory.MovementType")]
public enum MovementTypeEnum
{

    [Description("In")]
    In = 1,
    [Description("Out")]
    Out = 2

}
