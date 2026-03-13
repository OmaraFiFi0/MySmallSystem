import { EntityGrid } from '@serenity-is/corelib';
import { CategoriesColumns, CategoriesRow, CategoriesService } from '../../ServerTypes/StoreSystem';
import { CategoriesDialog } from './CategoriesDialog';

export class CategoriesGrid extends EntityGrid<CategoriesRow> {
    static override [Symbol.typeInfo] = this.registerClass("MySmallSystem.StoreSystem.");

    protected override getColumnsKey() { return CategoriesColumns.columnsKey; }
    protected override getDialogType() { return CategoriesDialog; }
    protected override getRowDefinition() { return CategoriesRow; }
    protected override getService() { return CategoriesService.baseUrl; }
}