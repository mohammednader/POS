import { Injectable } from '@angular/core';
import { ApiService } from './api.service';

@Injectable({ providedIn: 'root' })
export class ReportsService {
  constructor(private api: ApiService) {}
  getDaily(date: string, warehouseId: string) {
    return this.api.get<any>(`reports/daily?date=${date}&warehouseId=${warehouseId}`);
  }
  salesByCategory(warehouseId: string, from: string, to: string) {
    return this.api.get<any[]>(`analytics/sales-by-category?warehouseId=${warehouseId}&from=${from}&to=${to}`);
  }
  salesByPaymentMethod(warehouseId: string, from: string, to: string) {
    return this.api.get<any[]>(`analytics/sales-by-payment-method?warehouseId=${warehouseId}&from=${from}&to=${to}`);
  }
  cashFlow(warehouseId: string, from: string, to: string) {
    return this.api.get<any>(`analytics/cash-flow?warehouseId=${warehouseId}&from=${from}&to=${to}`);
  }
  profitability(warehouseId: string, from: string, to: string) {
    return this.api.get<any>(`analytics/profitability?warehouseId=${warehouseId}&from=${from}&to=${to}`);
  }
}
