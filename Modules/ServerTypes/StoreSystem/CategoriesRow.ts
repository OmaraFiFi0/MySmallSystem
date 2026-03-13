import { fieldsProxy } from "@serenity-is/corelib";

export interface CategoriesRow {
    CategoryId?: number;
    CategoryName?: string;
    IsActive?: boolean;
}

export abstract class CategoriesRow {
    static readonly idProperty = 'CategoryId';
    static readonly nameProperty = 'CategoryName';
    static readonly localTextPrefix = 'StoreSystem.Categories';
    static readonly deletePermission = 'Category';
    static readonly insertPermission = 'Category';
    static readonly readPermission = 'Category';
    static readonly updatePermission = 'Category';

    static readonly Fields = fieldsProxy<CategoriesRow>();
}