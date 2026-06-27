import { Component, OnInit, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { PurchasesService } from '../../core/services/purchases.service';

@Component({
  selector: 'app-purchases',
  standalone: true,
  imports: [CommonModule, FormsModule],
  template: `
    <h2 class="page-title">Purchase Orders</h2>
    <div class="toolbar">
      <button class="primary">+ New PO</button>
      <button class="info">Approve</button>
      <button class="danger">Cancel</button>
      <span class="spacer"></span>
      <button (click)="reload()">Reload</button>
    </div>
    <div class="card">
      <table>
        <thead><tr><th>PO #</th><th>Supplier</th><th>Status</th><th>Total</th><th>Expected</th></tr></thead>
        <tbody>
          <tr *ngFor="let po of pos()">
            <td>{{ po.poNumber }}</td>
            <td>{{ po.supplierId }}</td>
            <td>{{ po.status }}</td>
            <td>{{ po.totalAmount | number:'1.2-2' }}</td>
            <td>{{ po.expectedDeliveryDate | date:'yyyy-MM-dd' }}</td>
          </tr>
          <tr *ngIf="!pos().length"><td colspan="5" style="text-align:center;color:var(--subtext);padding:24px;">No purchase orders</td></tr>
        </tbody>
      </table>
    </div>
  `
})
export class PurchasesComponent implements OnInit {
  pos = signal<any[]>([]);
  constructor(private svc: PurchasesService) {}
  ngOnInit() { this.reload(); }
  reload() { this.svc.getAll().subscribe({ next: r => this.pos.set(r), error: () => this.pos.set([]) }); }
}
