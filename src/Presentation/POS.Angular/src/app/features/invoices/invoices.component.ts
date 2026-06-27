import { Component, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { InvoicesService } from '../../core/services/invoices.service';

@Component({
  selector: 'app-invoices',
  standalone: true,
  imports: [CommonModule, FormsModule],
  template: `
    <h2 class="page-title">Invoices</h2>
    <div class="toolbar">
      <input type="date" [(ngModel)]="from"/>
      <input type="date" [(ngModel)]="to"/>
      <button class="primary" (click)="load()">Search</button>
    </div>
    <div class="card">
      <table>
        <thead><tr><th>Number</th><th>Type</th><th>Status</th><th>Issued</th><th>Total</th><th>Reported</th></tr></thead>
        <tbody>
          <tr *ngFor="let i of invoices()">
            <td>{{ i.invoiceNumber }}</td>
            <td>{{ i.invoiceType }}</td>
            <td>{{ i.status }}</td>
            <td>{{ i.issueDate | date:'yyyy-MM-dd' }}</td>
            <td>{{ i.totalAmount | number:'1.2-2' }}</td>
            <td>{{ i.isReportedToAuthority ? '✔' : '—' }}</td>
          </tr>
          <tr *ngIf="!invoices().length"><td colspan="6" style="text-align:center;color:var(--subtext);padding:24px;">Pick a date range and search</td></tr>
        </tbody>
      </table>
    </div>
  `
})
export class InvoicesComponent {
  from = ''; to = '';
  invoices = signal<any[]>([]);
  constructor(private svc: InvoicesService) {}
  load() {
    if (!this.from || !this.to) return;
    this.svc.getByDateRange(this.from, this.to).subscribe({ next: r => this.invoices.set(r), error: () => this.invoices.set([]) });
  }
}
