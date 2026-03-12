import { ColumnsBase, fieldsProxy } from "@serenity-is/corelib";
import { Column } from "@serenity-is/sleekgrid";
import { ProductRow } from "./ProductRow";

export interface ProductColumns {
    ProductId: Column<ProductRow>;
    ProductCode: Column<ProductRow>;
    ProductName: Column<ProductRow>;
    CategoryName: Column<ProductRow>;
    CurrentStock: Column<ProductRow>;
    StockStatus: Column<ProductRow>;
    MinimumStock: Column<ProductRow>;
    UnitPrice: Column<ProductRow>;
    IsActive: Column<ProductRow>;
}

export class ProductColumns extends ColumnsBase<ProductRow> {
    static readonly columnsKey = 'Inventory.Product';
    static readonly Fields = fieldsProxy<ProductColumns>();
}