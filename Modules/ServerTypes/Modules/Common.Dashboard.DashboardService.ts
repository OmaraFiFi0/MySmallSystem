import { ServiceOptions, ServiceRequest, serviceRequest } from "@serenity-is/corelib";
import { GetLowStockCountResponse } from "./Common.Dashboard.GetLowStockCountResponse";

export namespace DashboardService {
    export const baseUrl = 'Inventory/Dashboard';

    export declare function GetLowStockCount(request: ServiceRequest, onSuccess?: (response: GetLowStockCountResponse) => void, opt?: ServiceOptions<any>): PromiseLike<GetLowStockCountResponse>;

    export const Methods = {
        GetLowStockCount: "Inventory/Dashboard/GetLowStockCount"
    } as const;

    [
        'GetLowStockCount'
    ].forEach(x => {
        (<any>DashboardService)[x] = function (r, s, o) {
            return serviceRequest(baseUrl + '/' + x, r, s, o);
        };
    });
}