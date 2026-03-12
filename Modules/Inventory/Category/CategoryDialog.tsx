import { Decorators, EntityDialog } from '@serenity-is/corelib';
import { CategoryForm, CategoryRow, CategoryService } from '../../ServerTypes/Inventory';

@Decorators.registerClass('MySmallSystem.Inventory.CategoryDialog')
export class CategoryDialog extends EntityDialog<CategoryRow, any> {
    protected override getFormKey() { return 'Inventory.Category'; }
    protected override getRowDefinition() { return CategoryRow; }
    protected override getService() { return CategoryService.baseUrl; }

    protected form = new CategoryForm(this.idPrefix);
}