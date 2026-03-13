import { fieldsProxy } from "@serenity-is/corelib";

export interface ProductsRow {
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

export abstract class ProductsRow {
    static readonly idProperty = 'ProductId';
    static readonly nameProperty = 'ProductCode';
    static readonly localTextPrefix = 'StoreSystem.Products';
    static readonly deletePermission = 'Product';
    static readonly insertPermission = 'Product';
    static readonly readPermission = 'Product';
    static readonly updatePermission = 'Product';

    static readonly Fields = fieldsProxy<ProductsRow>();
}