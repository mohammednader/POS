import { Injectable, computed, signal } from '@angular/core';
import { CartLine, ShopProduct } from '../models/product.model';

const KEY = 'shop.cart';

@Injectable({ providedIn: 'root' })
export class CartService {
  private readonly _lines = signal<CartLine[]>(this.load());
  readonly lines = this._lines.asReadonly();
  readonly itemCount = computed(() => this._lines().reduce((sum, l) => sum + l.quantity, 0));
  readonly subTotal = computed(() => this._lines().reduce((sum, l) => sum + l.product.price * l.quantity, 0));
  readonly shipping = computed(() => this.subTotal() >= 150 || this.subTotal() === 0 ? 0 : 15);
  readonly tax = computed(() => +(this.subTotal() * 0.15).toFixed(2));
  readonly total = computed(() => +(this.subTotal() + this.shipping() + this.tax()).toFixed(2));

  add(product: ShopProduct, quantity = 1): void {
    const lines = [...this._lines()];
    const idx = lines.findIndex(l => l.product.id === product.id);
    if (idx >= 0) lines[idx] = { ...lines[idx], quantity: lines[idx].quantity + quantity };
    else lines.push({ product, quantity });
    this._lines.set(lines);
    this.save();
  }

  setQuantity(productId: string, quantity: number): void {
    if (quantity <= 0) return this.remove(productId);
    this._lines.set(this._lines().map(l => l.product.id === productId ? { ...l, quantity } : l));
    this.save();
  }

  remove(productId: string): void {
    this._lines.set(this._lines().filter(l => l.product.id !== productId));
    this.save();
  }

  clear(): void { this._lines.set([]); this.save(); }

  private load(): CartLine[] {
    if (typeof localStorage === 'undefined') return [];
    try { return JSON.parse(localStorage.getItem(KEY) ?? '[]') as CartLine[]; }
    catch { return []; }
  }

  private save(): void {
    if (typeof localStorage !== 'undefined') localStorage.setItem(KEY, JSON.stringify(this._lines()));
  }
}
