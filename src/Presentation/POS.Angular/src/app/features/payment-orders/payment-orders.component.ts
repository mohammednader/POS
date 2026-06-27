import { Component, OnInit, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { PaymentOrdersService } from '../../core/services/payment-orders.service';

@Component({
  selector: 'app-payment-orders',
  standalone: true,
  imports: [CommonModule, FormsModule],
  template: `
    <h2 class="page-title">Payment Orders</h2>
    <div class="toolbar">
      <select [(ngModel)]="status" (change)="load()">
        <option value="Draft">Draft</option>
        <option value="PendingApproval">Pending Approval</option>
        <option value="Approved">Approved</option>
        <option value="Paid">Paid</option>
        <option value="Reconciled">Reconciled</option>
      </select>
      <span class="spacer"></span>
      <button class="primary">+ New Payment Order</button>
    </div>
    <div class="card">
      <table>
        <thead><tr><th>PO #</th><th>Beneficiary</th><th>Amount</th><th>Method</th><th>Status</th></tr></thead>
        <tbody>
          <tr *ngFor="let p of orders()">
            <td>{{ p.poNumber }}</td>
            <td>{{ p.beneficiary }}</td>
            <td>{{ p.amount | number:'1.2-2' }} {{ p.currency }}</td>
            <td>{{ p.paymentMethod }}</td>
            <td>{{ p.status }}</td>
          </tr>
          <tr *ngIf="!orders().length"><td colspan="5" style="text-align:center;color:var(--subtext);padding:24px;">None</td></tr>
        </tbody>
      </table>
    </div>
  `
})
export class PaymentOrdersComponent implements OnInit {
  status = 'PendingApproval';
  orders = signal<any[]>([]);
  constructor(private svc: PaymentOrdersService) {}
  ngOnInit() { this.load(); }
  load() { this.svc.getByStatus(this.status).subscribe({ next: r => this.orders.set(r), error: () => this.orders.set([]) }); }
}
