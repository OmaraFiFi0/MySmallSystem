import { ColumnsBase, fieldsProxy } from "@serenity-is/corelib";
import { Column } from "@serenity-is/sleekgrid";
import { CategoryRow } from "./CategoryRow";

export interface CategoryColumns {
    CategoryId: Column<CategoryRow>;
    CategoryName: Column<CategoryRow>;
    IsActive: Column<CategoryRow>;
}

export class CategoryColumns extends ColumnsBase<CategoryRow> {
    static readonly columnsKey = 'Inventory.Category';
    static readonly Fields = fieldsProxy<CategoryColumns>();
}