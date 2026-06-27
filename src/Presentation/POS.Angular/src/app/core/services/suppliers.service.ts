import { Injectable } from '@angular/core';
import { ApiService } from './api.service';

@Injectable({ providedIn: 'root' })
export class SuppliersService {
  constructor(private api: ApiService) {}
  getAll() { return this.api.get<any[]>('suppliers'); }
  getById(id: string) { return this.api.get<any>(`suppliers/${id}`); }
  create(body: any) { return this.api.post<{ id: string }>('suppliers', body); }
}
