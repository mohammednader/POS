import { Injectable } from '@angular/core';
import { Observable, of } from 'rxjs';
import { ShopProduct } from '../models/product.model';

const SAMPLE: ShopProduct[] = [
  { id: 'p1',  sku: 'SKU-1002', name: 'Cappuccino Coffee Pack 20pc',  nameAr: 'كابتشينو ٢٠ ظرف',  category: 'beverages', brand: 'Aroma',     price: 49.90, originalPrice: 89.00, discountPercent: 44, rating: 4.6, reviewCount: 8421, imageUrl: 'https://picsum.photos/seed/cap/400/400',     freeShipping: true,  inStock: true, isFlashSale: true },
  { id: 'p2',  sku: 'SKU-1003', name: 'Premium Latte Mix',            nameAr: 'لاتيه فاخر',        category: 'beverages', brand: 'Aroma',     price: 59.00, originalPrice: 99.00, discountPercent: 40, rating: 4.5, reviewCount: 3210, imageUrl: 'https://picsum.photos/seed/latte/400/400',   freeShipping: true,  inStock: true },
  { id: 'p3',  sku: 'SKU-2002', name: 'Chocolate Muffin (6 pack)',    nameAr: 'مافن شوكولاتة ٦ قطع', category: 'bakery',  brand: 'BakeHouse', price: 24.90, originalPrice: 39.00, discountPercent: 36, rating: 4.4, reviewCount: 1572, imageUrl: 'https://picsum.photos/seed/muffin/400/400',  freeShipping: false, inStock: true, isFlashSale: true },
  { id: 'p4',  sku: 'SKU-3001', name: 'Crispy Potato Chips XL',       nameAr: 'شيبس بطاطس كبير',   category: 'snacks',    brand: 'CrunchCo',  price: 12.50, originalPrice: 18.00, discountPercent: 30, rating: 4.2, reviewCount: 952,  imageUrl: 'https://picsum.photos/seed/chips/400/400',   freeShipping: false, inStock: true },
  { id: 'p5',  sku: 'SKU-4001', name: 'Fresh Whole Milk 1L (12-pack)',nameAr: 'حليب طازج ١ لتر',   category: 'dairy',     brand: 'Al-Rawabi', price: 79.00, originalPrice: 96.00, discountPercent: 17, rating: 4.7, reviewCount: 4231, imageUrl: 'https://picsum.photos/seed/milk/400/400',    freeShipping: true,  inStock: true },
  { id: 'p6',  sku: 'EL-1001',  name: 'Wireless Bluetooth Earbuds',   nameAr: 'سماعات بلوتوث لاسلكية', category: 'electronics', brand: 'SoundX', price: 149.00, originalPrice: 299.00, discountPercent: 50, rating: 4.6, reviewCount: 12450, imageUrl: 'https://picsum.photos/seed/earbuds/400/400', freeShipping: true, inStock: true, isFlashSale: true },
  { id: 'p7',  sku: 'EL-2001',  name: 'Smart Watch Series 7',         nameAr: 'ساعة ذكية',          category: 'electronics', brand: 'Tekno', price: 399.00, originalPrice: 599.00, discountPercent: 33, rating: 4.5, reviewCount: 8932, imageUrl: 'https://picsum.photos/seed/watch/400/400',   freeShipping: true,  inStock: true },
  { id: 'p8',  sku: 'FA-1001',  name: 'Cotton T-Shirt Premium',       nameAr: 'تيشيرت قطن فاخر',    category: 'fashion',     brand: 'UrbanFit', price: 49.00, originalPrice: 79.00, discountPercent: 38, rating: 4.4, reviewCount: 2341, imageUrl: 'https://picsum.photos/seed/shirt/400/400',   freeShipping: false, inStock: true },
  { id: 'p9',  sku: 'FA-2001',  name: 'Running Sneakers',             nameAr: 'حذاء رياضي',         category: 'fashion',     brand: 'UrbanFit', price: 199.00, originalPrice: 349.00, discountPercent: 43, rating: 4.7, reviewCount: 5642, imageUrl: 'https://picsum.photos/seed/shoes/400/400',  freeShipping: true,  inStock: true },
  { id: 'p10', sku: 'HM-1001',  name: 'Memory Foam Pillow',           nameAr: 'وسادة فوم',         category: 'home',        brand: 'CozyHome', price: 89.00,  originalPrice: 149.00, discountPercent: 40, rating: 4.5, reviewCount: 1230, imageUrl: 'https://picsum.photos/seed/pillow/400/400', freeShipping: true,  inStock: true },
  { id: 'p11', sku: 'HM-2001',  name: 'Stainless Steel Kettle 1.7L',  nameAr: 'غلاية ستانلس',      category: 'home',        brand: 'CozyHome', price: 119.00, originalPrice: 199.00, discountPercent: 40, rating: 4.6, reviewCount: 832,  imageUrl: 'https://picsum.photos/seed/kettle/400/400', freeShipping: true,  inStock: true },
  { id: 'p12', sku: 'SP-1001',  name: 'Yoga Mat Pro 6mm',             nameAr: 'سجادة يوغا',        category: 'sports',      brand: 'FitGear',  price: 79.00,  originalPrice: 129.00, discountPercent: 39, rating: 4.5, reviewCount: 1845, imageUrl: 'https://picsum.photos/seed/yoga/400/400',   freeShipping: false, inStock: true }
];

@Injectable({ providedIn: 'root' })
export class CatalogService {
  getAll(): Observable<ShopProduct[]> { return of(SAMPLE); }
  getById(id: string): Observable<ShopProduct | undefined> { return of(SAMPLE.find(p => p.id === id)); }
  byCategory(category: string): Observable<ShopProduct[]> {
    return of(category ? SAMPLE.filter(p => p.category === category) : SAMPLE);
  }
  flashSale(): Observable<ShopProduct[]> { return of(SAMPLE.filter(p => p.isFlashSale)); }
  search(term: string): Observable<ShopProduct[]> {
    const q = (term ?? '').toLowerCase();
    return of(SAMPLE.filter(p =>
      p.name.toLowerCase().includes(q) ||
      p.nameAr.includes(q) ||
      p.brand.toLowerCase().includes(q)));
  }
}
