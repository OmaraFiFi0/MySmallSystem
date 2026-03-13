import { fieldsProxy } from "@serenity-is/corelib";

export interface StockMovementsRow {
    MovementId?: number;
    ProductId?: number;
    MovementType?: number;
    Quantity?: number;
    MovementDate?: string;
    Notes?: string;
    InsertUserId?: number;
    ProductCode?: string;
    InsertUserUsername?: string;
}

export abstract class StockMovementsRow {
    static readonly idProperty = 'MovementId';
    static readonly nameProperty = 'Notes';
    static readonly localTextPrefix = 'StoreSystem.StockMovements';
    static readonly deletePermission = 'StockMovement';
    static readonly insertPermission = 'StockMovement';
    static readonly readPermission = 'StockMovement';
    static readonly updatePermission = 'StockMovement';

    static readonly Fields = fieldsProxy<StockMovementsRow>();
}