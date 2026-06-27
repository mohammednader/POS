import { Component, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { InventoryService } from '../../core/services/inventory.service';

@Component({
  selector: 'app-inventory',
  standalone: true,
  imports: [CommonModule, FormsModule],
  template: `
    <h2 class="page-title">Inventory &amp; Stock</h2>
    <div class="toolbar">
      <button class="primary">Receive</button>
      <button class="info">Issue</button>
      <button>Transfer</button>
      <button class="danger">Adjust</button>
      <span class="spacer"></span>
      <input [(ngModel)]="warehouseId" placeholder="Warehouse ID" style="max-width:300px"/>
      <button (click)="loadLowStock()">Low stock</button>
    </div>
    <div class="card">
      <table>
        <thead><tr><th>Product</th><th>SKU</th><th>On Hand</th><th>Reorder Point</th><th>Min</th></tr></thead>
        <tbody>
          <tr *ngFor="let s of items()">
            <td>{{ s.productName }}</td>
            <td>{{ s.sku }}</td>
            <td>{{ s.currentQuantity ?? s.quantityOnHand | number:'1.0-3' }}</td>
            <td>{{ s.reorderPoint | number:'1.0-3' }}</td>
            <td>{{ s.minStock | number:'1.0-3' }}</td>
          </tr>
          <tr *ngIf="!items().length"><td colspan="5" style="text-align:center;color:var(--subtext);padding:24px;">Set a warehouse ID and click Low stock</td></tr>
        </tbody>
      </table>
    </div>
  `
})
export class InventoryComponent {
  warehouseId = '';
  items = signal<any[]>([]);
  constructor(private svc: InventoryService) {}
  loadLowStock() {
    if (!this.warehouseId) return;
    this.svc.lowStock(this.warehouseId).subscribe({ next: r => this.items.set(r), error: () => this.items.set([]) });
  }
}
