import { fieldsProxy } from "@serenity-is/corelib";
import { MovementTypeEnum } from "../Modules/Inventory.StockMovement.MovementTypeEnum";

export interface StockMovementRow {
    MovementId?: number;
    ProductId?: number;
    MovementType?: MovementTypeEnum;
    Quantity?: number;
    MovementDate?: string;
    Notes?: string;
    InsertUserId?: number;
    ProductCode?: string;
    InsertUserUsername?: string;
}

export abstract class StockMovementRow {
    static readonly idProperty = 'MovementId';
    static readonly nameProperty = 'Notes';
    static readonly localTextPrefix = 'Inventory.StockMovement';
    static readonly deletePermission = 'StoreManagementSystem:StockMovements';
    static readonly insertPermission = 'StoreManagementSystem:StockMovements';
    static readonly readPermission = 'StoreManagementSystem:StockMovements';
    static readonly updatePermission = 'StoreManagementSystem:StockMovements';

    static readonly Fields = fieldsProxy<StockMovementRow>();
}