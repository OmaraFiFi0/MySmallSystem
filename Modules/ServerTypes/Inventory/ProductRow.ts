import { fieldsProxy } from "@serenity-is/corelib";

export interface ProductRow {
    ProductId?: number;
    ProductCode?: string;
    ProductName?: string;
    CategoryId?: number;
    CurrentStock?: number;
    MinimumStock?: number;
    UnitPrice?: number;
    IsActive?: boolean;
    CategoryName?: string;
}

export abstract class ProductRow {
    static readonly idProperty = 'ProductId';
    static readonly nameProperty = 'ProductCode';
    static readonly localTextPrefix = 'Inventory.Product';
    static readonly deletePermission = 'StoreManagementSystem:Products';
    static readonly insertPermission = 'StoreManagementSystem:Products';
    static readonly readPermission = 'StoreManagementSystem:Products';
    static readonly updatePermission = 'StoreManagementSystem:Products';

    static readonly Fields = fieldsProxy<ProductRow>();
}