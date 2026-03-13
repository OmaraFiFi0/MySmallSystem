import { ServiceResponse } from "@serenity-is/corelib";

export interface GetLowStockCountResponse extends ServiceResponse {
    Count?: number;
}