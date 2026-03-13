import { Decorators, Widget, serviceRequest } from '@serenity-is/corelib';

@Decorators.registerClass('MySmallSystem.Inventory.Dashboard.LowStockWidget')
export class LowStockWidget extends Widget<any> {

    constructor(container: any) {
        super(container);

        this.element.append(`
            <div class="slim-card" style="background:#dc3545;color:white;padding:15px;border-radius:8px">
                <h3>Low Stock Products</h3>
                <p style="font-size:2em" id="~_LowStockCount">Loading...</p>
            </div>
        `);
        this.loadCount();
    }

    private loadCount() {

        serviceRequest(
            'Inventory/Dashboard/GetLowStockCount',
            {},
            (response: any) => {

                const el = this.byId('LowStockCount');
                if (el) {
                    if ('textContent' in el) {
                        (el).textContent = (response?.Count ?? 0).toString();
                    } else {
                        (el as any).text((response?.Count ?? 0).toString());
                    }
                }

            });

    }
}