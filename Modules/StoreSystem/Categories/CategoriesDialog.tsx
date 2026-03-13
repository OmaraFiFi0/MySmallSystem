import { EntityDialog } from '@serenity-is/corelib';
import { CategoriesForm, CategoriesRow, CategoriesService } from '../../ServerTypes/StoreSystem';

export class CategoriesDialog extends EntityDialog<CategoriesRow, any> {
    static override [Symbol.typeInfo] = this.registerClass("MySmallSystem.StoreSystem.");

    protected override getFormKey() { return CategoriesForm.formKey; }
    protected override getRowDefinition() { return CategoriesRow; }
    protected override getService() { return CategoriesService.baseUrl; }

    protected form = new CategoriesForm(this.idPrefix);
}