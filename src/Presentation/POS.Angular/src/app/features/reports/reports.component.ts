import { Component, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { ReportsService } from '../../core/services/reports.service';

@Component({
  selector: 'app-reports',
  standalone: true,
  imports: [CommonModule, FormsModule],
  template: `
    <h2 class="page-title">Daily Z-Report</h2>
    <div class="toolbar">
      <input type="date" [(ngModel)]="date"/>
      <input [(ngModel)]="warehouseId" placeholder="Warehouse ID" style="min-width:300px"/>
      <button class="primary" (click)="load()">Load</button>
    </div>
    <div *ngIf="report() as r" style="display:grid;grid-template-columns:repeat(4,1fr);gap:12px;margin-bottom:16px;">
      <div class="card"><small>Total Sales</small><h3 style="color:var(--green)">{{ r.totalSales | number:'1.2-2' }}</h3></div>
      <div class="card"><small>Cash</small><h3 style="color:var(--yellow)">{{ r.totalCash | number:'1.2-2' }}</h3></div>
      <div class="card"><small>Card</small><h3 style="color:var(--blue)">{{ r.totalCard | number:'1.2-2' }}</h3></div>
      <div class="card"><small>Variance</small><h3 style="color:var(--red)">{{ r.cashVariance | number:'1.2-2' }}</h3></div>
    </div>
    <div *ngIf="report() as r" class="card">
      <h3>Top Products</h3>
      <table>
        <thead><tr><th>Product</th><th>Qty</th><th>Revenue</th></tr></thead>
        <tbody>
          <tr *ngFor="let p of r.topProducts"><td>{{ p.productName }}</td><td>{{ p.quantitySold }}</td><td>{{ p.revenue | number:'1.2-2' }}</td></tr>
        </tbody>
      </table>
    </div>
  `
})
export class ReportsComponent {
  date = new Date().toISOString().slice(0, 10);
  warehouseId = '';
  report = signal<any | null>(null);
  constructor(private svc: ReportsService) {}
  load() {
    if (!this.warehouseId) return;
    this.svc.getDaily(this.date, this.warehouseId).subscribe({ next: r => this.report.set(r), error: () => this.report.set(null) });
  }
}
