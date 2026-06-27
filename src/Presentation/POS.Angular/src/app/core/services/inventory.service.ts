import { Injectable } from '@angular/core';
import { ApiService } from './api.service';

@Injectable({ providedIn: 'root' })
export class InventoryService {
  constructor(private api: ApiService) {}
  receive(body: any)  { return this.api.post<{ grnId: string }>('inventory/receive', body); }
  issue(body: any)    { return this.api.post<{ ginId: string }>('stock/issue', body); }
  transfer(body: any) { return this.api.post<any>('stock/transfer', body); }
  adjust(body: any)   { return this.api.post<{ movementId: string }>('stock/adjust', body); }
  cycleCount(body: any) { return this.api.post<{ variances: number }>('stock/cycle-count', body); }
  getBalance(productId: string, warehouseId?: string) {
    const q = warehouseId ? `&warehouseId=${warehouseId}` : '';
    return this.api.get<any[]>(`stock/balance?productId=${productId}${q}`);
  }
  movements(filter: any = {}) {
    const qs = Object.entries(filter).filter(([_, v]) => v != null).map(([k, v]) => `${k}=${v}`).join('&');
    return this.api.get<any[]>(`stock/movements${qs ? '?' + qs : ''}`);
  }
  lowStock(warehouseId: string) { return this.api.get<any[]>(`stock/low-stock?warehouseId=${warehouseId}`); }
}
