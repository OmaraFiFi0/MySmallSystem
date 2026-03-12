import { ColumnsBase, fieldsProxy } from "@serenity-is/corelib";
import { Column } from "@serenity-is/sleekgrid";
import { MovementTypeEnum } from "../Modules/Inventory.StockMovement.MovementTypeEnum";
import { StockMovementRow } from "./StockMovementRow";

export interface StockMovementColumns {
    MovementId: Column<StockMovementRow>;
    ProductName: Column<StockMovementRow>;
    MovementType: Column<StockMovementRow>;
    Quantity: Column<StockMovementRow>;
    MovementDate: Column<StockMovementRow>;
    Notes: Column<StockMovementRow>;
    InsertUserName: Column<StockMovementRow>;
}

export class StockMovementColumns extends ColumnsBase<StockMovementRow> {
    static readonly columnsKey = 'Inventory.StockMovement';
    static readonly Fields = fieldsProxy<StockMovementColumns>();
}

[MovementTypeEnum]; // referenced types