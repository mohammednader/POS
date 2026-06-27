import { Injectable } from '@angular/core';
import { ApiService } from './api.service';

export interface OrderLineDto { productId: string; productName: string; quantity: number; unitPrice: number; lineTotal: number; }
export interface PaymentDto   { method: string; amount: number; }
export interface OrderDto     { id: string; orderNumber: string; status: string; totalAmount: number; lines: OrderLineDto[]; payments: PaymentDto[]; }
export interface OrderSummary { id: string; orderNumber: string; status: string; totalAmount: number; itemCount: number; createdAt: string; }

@Injectable({ providedIn: 'root' })
export class OrdersService {
  constructor(private api: ApiService) {}
  create(body: { shiftSessionId: string; warehouseId: string; salesChannel?: string; customerId?: string }) { return this.api.post<{ id: string }>('orders', body); }
  getById(id: string) { return this.api.get<OrderDto>(`orders/${id}`); }
  addLine(id: string, line: { productId: string; productName: string; quantity: number; unitPrice: number; taxRate: number; discountAmount?: number }) {
    return this.api.post<void>(`orders/${id}/lines`, line);
  }
  close(id: string) { return this.api.post<{ invoiceId: string }>(`orders/${id}/close`, {}); }
  void(id: string, reason: string) { return this.api.post<void>(`orders/${id}/void`, { reason }); }
  hold(id: string) { return this.api.post<void>(`orders/${id}/hold`, {}); }
  addPayment(id: string, payment: { method: string; amount: number; reference?: string }) { return this.api.post<void>(`orders/${id}/payments`, payment); }
  active(warehouseId: string) { return this.api.get<OrderSummary[]>(`orders/active?warehouseId=${warehouseId}`); }
  byDate(warehouseId: string, from: string, to: string) {
    return this.api.get<OrderSummary[]>(`orders/by-date?warehouseId=${warehouseId}&from=${from}&to=${to}`);
  }
}
