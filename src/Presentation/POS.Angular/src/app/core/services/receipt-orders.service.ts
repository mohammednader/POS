import { Injectable } from '@angular/core';
import { ApiService } from './api.service';

@Injectable({ providedIn: 'root' })
export class ReceiptOrdersService {
  constructor(private api: ApiService) {}
  create(body: any) { return this.api.post<{ id: string }>('receiptorders', body); }
  verify(id: string, verifiedBy: string) { return this.api.post<void>(`receiptorders/${id}/verify`, { verifiedBy }); }
  post(id: string) { return this.api.post<void>(`receiptorders/${id}/post`, {}); }
  reconcile(id: string) { return this.api.post<void>(`receiptorders/${id}/reconcile`, {}); }
  getByStatus(status: string) { return this.api.get<any[]>(`receiptorders?status=${status}`); }
  byDate(from: string, to: string) { return this.api.get<any[]>(`receiptorders/by-date?from=${from}&to=${to}`); }
}
