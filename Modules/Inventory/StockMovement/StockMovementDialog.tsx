import { EntityDialog } from '@serenity-is/corelib';
import { StockMovementForm, StockMovementRow, StockMovementService } from '../../ServerTypes/Inventory';

export class StockMovementDialog extends EntityDialog<StockMovementRow, any> {
    static override [Symbol.typeInfo] = this.registerClass("MySmallSystem.Inventory.");

    protected override getFormKey() { return StockMovementForm.formKey; }
    protected override getRowDefinition() { return StockMovementRow; }
    protected override getService() { return StockMovementService.baseUrl; }

    protected form = new StockMovementForm(this.idPrefix);
}