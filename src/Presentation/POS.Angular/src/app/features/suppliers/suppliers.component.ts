import { Component, OnInit, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { SuppliersService } from '../../core/services/suppliers.service';

@Component({
  selector: 'app-suppliers',
  standalone: true,
  imports: [CommonModule, FormsModule],
  template: `
    <h2 class="page-title">Suppliers</h2>
    <div style="display:grid;grid-template-columns:1fr 300px;gap:16px;">
      <div class="card">
        <table>
          <thead><tr><th>Name</th><th>Tax #</th><th>Terms</th><th>Outstanding</th></tr></thead>
          <tbody>
            <tr *ngFor="let s of suppliers()">
              <td>{{ s.name }}</td><td>{{ s.taxNumber }}</td>
              <td>{{ s.paymentTermsDays }} d</td><td>{{ s.outstandingBalance | number:'1.2-2' }}</td>
            </tr>
            <tr *ngIf="!suppliers().length"><td colspan="4" style="text-align:center;color:var(--subtext);padding:24px;">No suppliers</td></tr>
          </tbody>
        </table>
      </div>
      <div class="card">
        <h3>Add Supplier</h3>
        <div class="form-row"><label>Name</label><input [(ngModel)]="newS.name"/></div>
        <div class="form-row"><label>Tax #</label><input [(ngModel)]="newS.taxNumber"/></div>
        <div class="form-row"><label>Payment Terms (days)</label><input type="number" [(ngModel)]="newS.paymentTermsDays"/></div>
        <button class="primary" (click)="add()" style="width:100%;margin-top:8px;">Add</button>
        <p *ngIf="status" style="color:var(--green);margin-top:8px;">{{ status }}</p>
      </div>
    </div>
  `
})
export class SuppliersComponent implements OnInit {
  suppliers = signal<any[]>([]);
  status = '';
  newS = { name: '', taxNumber: '', paymentTermsDays: 30 };
  constructor(private svc: SuppliersService) {}
  ngOnInit() { this.reload(); }
  reload() { this.svc.getAll().subscribe({ next: r => this.suppliers.set(r), error: () => this.suppliers.set([]) }); }
  add() {
    if (!this.newS.name) { this.status = 'Name required'; return; }
    this.svc.create(this.newS).subscribe({
      next: () => { this.status = 'Saved'; this.reload(); this.newS = { name: '', taxNumber: '', paymentTermsDays: 30 }; },
      error: () => this.status = 'Save failed'
    });
  }
}
