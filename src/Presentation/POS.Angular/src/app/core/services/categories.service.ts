import { Injectable } from '@angular/core';
import { ApiService } from './api.service';

@Injectable({ providedIn: 'root' })
export class CategoriesService {
  constructor(private api: ApiService) {}
  getAll() { return this.api.get<any[]>('categories'); }
  create(body: { name: string; nameAr: string; parentCategoryId?: string }) {
    return this.api.post<{ id: string }>('categories', body);
  }
}
