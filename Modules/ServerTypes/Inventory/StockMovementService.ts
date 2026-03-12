import { DeleteRequest, DeleteResponse, ListRequest, ListResponse, RetrieveRequest, RetrieveResponse, SaveRequest, SaveResponse, ServiceOptions, serviceRequest } from "@serenity-is/corelib";
import { StockMovementRow } from "./StockMovementRow";

export namespace StockMovementService {
    export const baseUrl = 'Inventory/StockMovement';

    export declare function Create(request: SaveRequest<StockMovementRow>, onSuccess?: (response: SaveResponse) => void, opt?: ServiceOptions<any>): PromiseLike<SaveResponse>;
    export declare function Update(request: SaveRequest<StockMovementRow>, onSuccess?: (response: SaveResponse) => void, opt?: ServiceOptions<any>): PromiseLike<SaveResponse>;
    export declare function Delete(request: DeleteRequest, onSuccess?: (response: DeleteResponse) => void, opt?: ServiceOptions<any>): PromiseLike<DeleteResponse>;
    export declare function Retrieve(request: RetrieveRequest, onSuccess?: (response: RetrieveResponse<StockMovementRow>) => void, opt?: ServiceOptions<any>): PromiseLike<RetrieveResponse<StockMovementRow>>;
    export declare function List(request: ListRequest, onSuccess?: (response: ListResponse<StockMovementRow>) => void, opt?: ServiceOptions<any>): PromiseLike<ListResponse<StockMovementRow>>;

    export const Methods = {
        Create: "Inventory/StockMovement/Create",
        Update: "Inventory/StockMovement/Update",
        Delete: "Inventory/StockMovement/Delete",
        Retrieve: "Inventory/StockMovement/Retrieve",
        List: "Inventory/StockMovement/List"
    } as const;

    [
        'Create',
        'Update',
        'Delete',
        'Retrieve',
        'List'
    ].forEach(x => {
        (<any>StockMovementService)[x] = function (r, s, o) {
            return serviceRequest(baseUrl + '/' + x, r, s, o);
        };
    });
}