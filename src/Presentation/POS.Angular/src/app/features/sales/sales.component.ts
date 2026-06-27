import { Component, OnInit, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { ApiService } from '../../core/services/api.service';

interface OrderLine { productName: string; quantity: number; unitPrice: number; }
interface Order { id: string; orderNumber: string; totalAmount: number; lines: OrderLine[]; }

@Component({
  selector: 'app-sales',
  standalone: true,
  imports: [CommonModule, FormsModule],
  template: `
    <div class="sales-container">
      <div class="products-panel">
        <h2>Products</h2>
        <input [(ngModel)]="searchTerm" placeholder="Search products..." class="search-input"/>
      </div>
      <div class="order-panel">
        <h2>Current Order</h2>
        <div *ngFor="let line of currentOrder()?.lines" class="order-line">
          <span>{{ line.productName }}</span>
          <span>{{ line.quantity }}x</span>
          <span>{{ line.unitPrice | currency }}</span>
        </div>
        <div class="order-total">
          <strong>Total: {{ currentOrder()?.totalAmount | currency }}</strong>
        </div>
        <button (click)="closeOrder()" class="btn-charge">Charge</button>
      </div>
    </div>
  `,
  styles: [`
    .sales-container { display: flex; height: 100vh; }
    .products-panel { flex: 1; padding: 16px; }
    .order-panel { width: 380px; background: #181825; padding: 16px; }
    .search-input { width: 100%; padding: 8px; margin-bottom: 12px; }
    .order-line { display: flex; justify-content: space-between; padding: 8px; }
    .order-total { font-size: 1.2em; margin: 16px 0; }
    .btn-charge { width: 100%; padding: 14px; background: #a6e3a1; border: none; font-weight: bold; cursor: pointer; }
  `]
})
export class SalesComponent implements OnInit {
  searchTerm = '';
  currentOrder = signal<Order | null>(null);

  constructor(private api: ApiService) {}
  ngOnInit() {}

  closeOrder() {
    const orderId = this.currentOrder()?.id;
    if (orderId) {
      this.api.post<{ invoiceId: string }>(`orders/${orderId}/close`, {}).subscribe();
    }
  }
}
