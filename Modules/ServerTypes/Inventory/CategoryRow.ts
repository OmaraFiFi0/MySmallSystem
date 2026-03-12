import { fieldsProxy } from "@serenity-is/corelib";

export interface CategoryRow {
    CategoryId?: number;
    CategoryName?: string;
    IsActive?: boolean;
}

export abstract class CategoryRow {
    static readonly idProperty = 'CategoryId';
    static readonly nameProperty = 'CategoryName';
    static readonly localTextPrefix = 'Inventory.Category';
    static readonly deletePermission = 'StoreManagementSystem:Categories';
    static readonly insertPermission = 'StoreManagementSystem:Categories';
    static readonly readPermission = 'StoreManagementSystem:Categories';
    static readonly updatePermission = 'StoreManagementSystem:Categories';

    static readonly Fields = fieldsProxy<CategoryRow>();
}