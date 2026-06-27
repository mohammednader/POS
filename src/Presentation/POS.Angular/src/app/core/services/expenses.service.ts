import { Injectable } from '@angular/core';
import { ApiService } from './api.service';

@Injectable({ providedIn: 'root' })
export class ExpensesService {
  constructor(private api: ApiService) {}
  create(body: any) { return this.api.post<{ id: string }>('expenses', body); }
  getByDateRange(from: string, to: string, category?: string) {
    const c = category ? `&category=${category}` : '';
    return this.api.get<any[]>(`expenses?from=${from}&to=${to}${c}`);
  }
  summaryByCategory(from: string, to: string) {
    return this.api.get<any[]>(`expenses/summary-by-category?from=${from}&to=${to}`);
  }
}
