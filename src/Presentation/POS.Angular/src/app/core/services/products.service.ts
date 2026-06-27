import { Injectable } from '@angular/core';
import { ApiService } from './api.service';

export interface ProductDto {
  id: string; sku: string; barcode: string; name: string; nameAr: string;
  categoryId: string; unitOfMeasure: string;
  costPrice: number; sellingPrice: number; taxRate: number;
  isActive: boolean; reorderPoint: number; minStock: number; maxStock: number;
}

@Injectable({ providedIn: 'root' })
export class ProductsService {
  constructor(private api: ApiService) {}
  getAll() { return this.api.get<ProductDto[]>('products'); }
  getById(id: string) { return this.api.get<ProductDto>(`products/${id}`); }
  search(term: string) { return this.api.get<ProductDto[]>(`products/search?term=${encodeURIComponent(term)}`); }
  byBarcode(barcode: string) { return this.api.get<ProductDto>(`products/by-barcode/${barcode}`); }
  lowStock() { return this.api.get<ProductDto[]>('products/low-stock'); }
  create(body: Partial<ProductDto>) { return this.api.post<{ id: string }>('products', body); }
  updatePrice(id: string, newPrice: number) { return this.api.put<void>(`products/${id}/price`, newPrice); }
  updateCost(id: string, newCost: number) { return this.api.put<void>(`products/${id}/cost`, newCost); }
}
