import { EntityDialog } from '@serenity-is/corelib';
import { StockMovementsForm, StockMovementsRow, StockMovementsService } from '../../ServerTypes/StoreSystem';

export class StockMovementsDialog extends EntityDialog<StockMovementsRow, any> {
    static override [Symbol.typeInfo] = this.registerClass("MySmallSystem.StoreSystem.");

    protected override getFormKey() { return StockMovementsForm.formKey; }
    protected override getRowDefinition() { return StockMovementsRow; }
    protected override getService() { return StockMovementsService.baseUrl; }

    protected form = new StockMovementsForm(this.idPrefix);
}