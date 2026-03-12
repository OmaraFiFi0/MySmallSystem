import { DateEditor, EnumEditor, initFormType, IntegerEditor, LookupEditor, PrefixedContext, ServiceLookupEditor, StringEditor } from "@serenity-is/corelib";
import { MovementTypeEnum } from "../Modules/Inventory.StockMovement.MovementTypeEnum";

export interface StockMovementForm {
    ProductId: ServiceLookupEditor;
    MovementType: EnumEditor;
    Quantity: IntegerEditor;
    MovementDate: DateEditor;
    Notes: StringEditor;
    InsertUserId: LookupEditor;
}

export class StockMovementForm extends PrefixedContext {
    static readonly formKey = 'Inventory.StockMovement';
    private static init: boolean;

    constructor(prefix: string) {
        super(prefix);

        if (!StockMovementForm.init) {
            StockMovementForm.init = true;

            var w0 = ServiceLookupEditor;
            var w1 = EnumEditor;
            var w2 = IntegerEditor;
            var w3 = DateEditor;
            var w4 = StringEditor;
            var w5 = LookupEditor;

            initFormType(StockMovementForm, [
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

[MovementTypeEnum]; // referenced types