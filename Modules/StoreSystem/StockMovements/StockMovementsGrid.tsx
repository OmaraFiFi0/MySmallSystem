import { EntityGrid } from '@serenity-is/corelib';
import { StockMovementsColumns, StockMovementsRow, StockMovementsService } from '../../ServerTypes/StoreSystem';
import { StockMovementsDialog } from './StockMovementsDialog';

export class StockMovementsGrid extends EntityGrid<StockMovementsRow> {
    static override [Symbol.typeInfo] = this.registerClass("MySmallSystem.StoreSystem.");


    protected override getColumnsKey() {
        return StockMovementsColumns.columnsKey;
    }

    protected override getDialogType() {
        return StockMovementsDialog;
    }

    protected override getRowDefinition() {
        return StockMovementsRow;
    }

    protected override getService() {
        return StockMovementsService.baseUrl;
    }

    constructor(container: any) {
        super(container);
    }

    protected override getColumns() {
        const columns = super.getColumns();

        const typeCol = columns.find(x => x.field === 'MovementType');
        if (typeCol) {
            typeCol.format = ctx => {
                const type = ctx.item.MovementType;
                if (type === 1 ) {
                    return `<span class="badge badge-success" style="background-color: #28a745;">In</span>`;
                } else if (type === 2)
                {
                    return `<span class="badge badge-danger" style="background-color: #dc3545;">Out</span>`;
                }
            };
        }

        return columns;
    }

    protected override onViewSubmit(): boolean {
        if (!super.onViewSubmit())
            return false;
        const productId = this.getProductIdFromQuery();
        if (productId) {
            this.view.params['EqualityFilter'] = this.view.params['EqualityFilter'] || {};
            this.view.params['EqualityFilter']['ProductId'] = productId;
        }

        return true;
    }

    private getProductIdFromQuery(): number | null {
        const query = window.location.search.substring(1);
        const vars = query.split('&');
        for (let v of vars) {
            const pair = v.split('=');
            if (pair[0] === 'productId') {
                return parseInt(pair[1], 10);
            }
        }
        return null;
    }

}