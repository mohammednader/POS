import { Injectable } from '@angular/core';
import { ApiService } from './api.service';

@Injectable({ providedIn: 'root' })
export class PurchasesService {
  constructor(private api: ApiService) {}
  createPO(body: any) { return this.api.post<{ id: string }>('purchaseorders', body); }
  getAll(status?: string) { return this.api.get<any[]>(`purchase-orders${status ? '?status=' + status : ''}`); }
  getById(id: string) { return this.api.get<any>(`purchase-orders/${id}`); }
  submit(id: string) { return this.api.post<void>(`purchase-orders/${id}/submit`, {}); }
  approve(id: string, approvedBy: string) { return this.api.post<void>(`purchase-orders/${id}/approve`, { approvedBy }); }
  cancel(id: string) { return this.api.post<void>(`purchase-orders/${id}/cancel`, {}); }
}
