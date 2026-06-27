import { Injectable } from '@angular/core';
import { ApiService } from './api.service';

@Injectable({ providedIn: 'root' })
export class CustomersService {
  constructor(private api: ApiService) {}
  getAll() { return this.api.get<any[]>('customers'); }
  getById(id: string) { return this.api.get<any>(`customers/${id}`); }
  search(term: string) { return this.api.get<any[]>(`customers/search?term=${encodeURIComponent(term)}`); }
  create(body: any) { return this.api.post<{ id: string }>('customers', body); }
}
