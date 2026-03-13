import { DateEditor, EnumEditor, initFormType, IntegerEditor, LookupEditor, PrefixedContext, ServiceLookupEditor, StringEditor } from "@serenity-is/corelib";

export interface StockMovementsForm {
    ProductId: ServiceLookupEditor;
    MovementType: EnumEditor;
    Quantity: IntegerEditor;
    MovementDate: DateEditor;
    Notes: StringEditor;
    InsertUserId: LookupEditor;
}

export class StockMovementsForm extends PrefixedContext {
    static readonly formKey = 'StoreSystem.StockMovements';
    private static init: boolean;

    constructor(prefix: string) {
        super(prefix);

        if (!StockMovementsForm.init) {
            StockMovementsForm.init = true;

            var w0 = ServiceLookupEditor;
            var w1 = EnumEditor;
            var w2 = IntegerEditor;
            var w3 = DateEditor;
            var w4 = StringEditor;
            var w5 = LookupEditor;

            initFormType(StockMovementsForm, [
                'ProductId', w0,
                'MovementType', w1,
                'Quantity', w2,
                'MovementDate', w3,
                'Notes', w4,
                'InsertUserId', w5
            ]);
        }
    }
}