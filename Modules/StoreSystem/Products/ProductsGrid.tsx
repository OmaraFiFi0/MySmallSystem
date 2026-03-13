import { EntityGrid } from '@serenity-is/corelib';
import { ProductsColumns, ProductsRow, ProductsService } from '../../ServerTypes/StoreSystem';
import { ProductsDialog } from './ProductsDialog';

export class ProductsGrid extends EntityGrid<ProductsRow> {
    static override [Symbol.typeInfo] = this.registerClass("MySmallSystem.StoreSystem.");

    constructor(container: HTMLElement) {
        super(container);
    }

    protected override getColumnsKey() {
        return 'Inventory.Product';
    }

    protected override getDialogType() {
        return ProductsDialog;
    }

    protected override getRowDefinition() {
        return ProductsRow;
    }

    protected override getService() {
        return ProductsService.baseUrl;
    }

    protected override getColumns() {
        const columns = super.getColumns();

        // تنسيق StockStatus
        const stockCol = columns.find(x => x.field === 'StockStatus');
        if (stockCol) {
            stockCol.format = ctx => {
                const current = ctx.item.CurrentStock;
                const min = ctx.item.MinimumStock;
                if (current < min)
                    return `<span class="badge badge-danger" style="background-color: #dc3545;">Low Stock</span>`;
                else
                    return `<span class="badge badge-success" style="background-color: #28a745;">In Stock</span>`;
            };
        }

        columns.push({
            field: 'ViewMovements',
            name: 'Movements',
            format: ctx =>
                `<a href="/Inventory/StockMovement?productId=${ctx.item.ProductId}">View Movements</a>`
        });

        return columns;
    }

    protected override getQuickFilters() {
        const filters = super.getQuickFilters();
        const fld = ProductsRow.Fields;

        const categoryFilter = filters.find(x => x.field === fld.CategoryId);
        if (categoryFilter) {
            categoryFilter.title = 'Category';
            categoryFilter.handler = ctx => {
                ctx.equalityFilter[fld.CategoryId] = ctx.value;
            };
        }

        return filters;
    }
}