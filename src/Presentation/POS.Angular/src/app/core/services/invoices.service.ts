import { Injectable } from '@angular/core';
import { ApiService } from './api.service';

@Injectable({ providedIn: 'root' })
export class InvoicesService {
  constructor(private api: ApiService) {}
  createB2B(body: any)        { return this.api.post<{ id: string }>('invoices/b2b', body); }
  createCreditNote(body: any) { return this.api.post<{ id: string }>('invoices/credit-note', body); }
  createDebitNote(body: any)  { return this.api.post<{ id: string }>('invoices/debit-note', body); }
  reportToAuthority(id: string, profile: string) { return this.api.post<void>(`invoices/${id}/report`, { complianceProfile: profile }); }
  getById(id: string) { return this.api.get<any>(`invoices/${id}`); }
  getByDateRange(from: string, to: string) { return this.api.get<any[]>(`invoices?from=${from}&to=${to}`); }
  getByCustomer(customerId: string) { return this.api.get<any[]>(`invoices/by-customer/${customerId}`); }
}
