import { registerEnum } from "@serenity-is/corelib";

export enum MovementTypeEnum {
    In = 1,
    Out = 2
}
registerEnum(MovementTypeEnum, 'MySmallSystem.Modules.Inventory.StockMovement.MovementTypeEnum', 'Inventory.MovementType');