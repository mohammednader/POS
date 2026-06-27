import { Component, OnInit, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { ReceiptOrdersService } from '../../core/services/receipt-orders.service';

@Component({
  selector: 'app-receipt-orders',
  standalone: true,
  imports: [CommonModule, FormsModule],
  template: `
    <h2 class="page-title">Receipt Orders</h2>
    <div class="toolbar">
      <select [(ngModel)]="status" (change)="load()">
        <option value="Draft">Draft</option>
        <option value="Verified">Verified</option>
        <option value="Posted">Posted</option>
        <option value="Reconciled">Reconciled</option>
      </select>
      <span class="spacer"></span>
      <button class="primary">+ New Receipt Order</button>
    </div>
    <div class="card">
      <table>
        <thead><tr><th>RO #</th><th>Payer</th><th>Amount</th><th>Method</th><th>Status</th></tr></thead>
        <tbody>
          <tr *ngFor="let r of orders()">
            <td>{{ r.roNumber }}</td>
            <td>{{ r.payer }}</td>
            <td>{{ r.amount | number:'1.2-2' }} {{ r.currency }}</td>
            <td>{{ r.paymentMethod }}</td>
            <td>{{ r.status }}</td>
          </tr>
          <tr *ngIf="!orders().length"><td colspan="5" style="text-align:center;color:var(--subtext);padding:24px;">None</td></tr>
        </tbody>
      </table>
    </div>
  `
})
export class ReceiptOrdersComponent implements OnInit {
  status = 'Verified';
  orders = signal<any[]>([]);
  constructor(private svc: ReceiptOrdersService) {}
  ngOnInit() { this.load(); }
  load() { this.svc.getByStatus(this.status).subscribe({ next: r => this.orders.set(r), error: () => this.orders.set([]) }); }
}
