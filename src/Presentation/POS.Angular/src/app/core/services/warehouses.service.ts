import { Injectable } from '@angular/core';
import { ApiService } from './api.service';

@Injectable({ providedIn: 'root' })
export class WarehousesService {
  constructor(private api: ApiService) {}
  getAll() { return this.api.get<any[]>('warehouses'); }
  getById(id: string) { return this.api.get<any>(`warehouses/${id}`); }
  create(body: any) { return this.api.post<{ id: string }>('warehouses', body); }
}
