import { BooleanEditor, initFormType, PrefixedContext, StringEditor } from "@serenity-is/corelib";

export interface CategoryForm {
    CategoryName: StringEditor;
    IsActive: BooleanEditor;
}

export class CategoryForm extends PrefixedContext {
    static readonly formKey = 'Inventory.Category';
    private static init: boolean;

    constructor(prefix: string) {
        super(prefix);

        if (!CategoryForm.init) {
            CategoryForm.init = true;

            var w0 = StringEditor;
            var w1 = BooleanEditor;

            initFormType(CategoryForm, [
                'CategoryName', w0,
                'IsActive', w1
            ]);
        }
    }
}