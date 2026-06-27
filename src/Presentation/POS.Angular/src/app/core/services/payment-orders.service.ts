import { Injectable } from '@angular/core';
import { ApiService } from './api.service';

@Injectable({ providedIn: 'root' })
export class PaymentOrdersService {
  constructor(private api: ApiService) {}
  create(body: any) { return this.api.post<{ id: string }>('paymentorders', body); }
  submit(id: string) { return this.api.post<void>(`paymentorders/${id}/submit`, {}); }
  approve(id: string, approver: string) { return this.api.post<void>(`paymentorders/${id}/approve`, { approver }); }
  markPaid(id: string) { return this.api.post<void>(`paymentorders/${id}/mark-paid`, {}); }
  reconcile(id: string) { return this.api.post<void>(`paymentorders/${id}/reconcile`, {}); }
  getByStatus(status: string) { return this.api.get<any[]>(`paymentorders?status=${status}`); }
  pendingApproval() { return this.api.get<any[]>('paymentorders/pending-approval'); }
}
