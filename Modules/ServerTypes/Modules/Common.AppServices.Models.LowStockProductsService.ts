import { ServiceOptions, ServiceRequest, serviceRequest } from "@serenity-is/corelib";

export namespace LowStockProductsService {
    export const baseUrl = 'HasNoRoute/LowStockProductsService';

    export declare function List(request: ServiceRequest, onSuccess?: (response: any) => void, opt?: ServiceOptions<any>): PromiseLike<any>;

    export const Methods = {
        List: "HasNoRoute/LowStockProductsService/List"
    } as const;

    [
        'List'
    ].forEach(x => {
        (<any>LowStockProductsService)[x] = function (r, s, o) {
            return serviceRequest(baseUrl + '/' + x, r, s, o);
        };
    });
}