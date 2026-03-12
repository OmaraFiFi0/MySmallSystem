import { Decorators, EntityGrid } from '@serenity-is/corelib';
import { StockMovementColumns, StockMovementRow, StockMovementService } from '../../ServerTypes/Inventory';
import { StockMovementDialog } from './StockMovementDialog';
import { MovementTypeEnum } from '../../ServerTypes/Modules';

@Decorators.registerClass('MySmallSystem.Inventory.StockMovementGrid')
export class StockMovementGrid extends EntityGrid<StockMovementRow, any> {

    protected override getColumnsKey() {
        return StockMovementColumns.columnsKey;
    }

    protected override getDialogType() {
        return StockMovementDialog;
    }

    protected override getRowDefinition() {
        return StockMovementRow;
    }

    protected override getService() {
        return StockMovementService.baseUrl;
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
                if (type === MovementTypeEnum.In) {
                    return `<span class="badge badge-success" style="background-color: #28a745;">In</span>`;
                } else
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