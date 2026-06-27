import { Component, OnInit, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { CustomersService } from '../../core/services/customers.service';

@Component({
  selector: 'app-customers',
  standalone: true,
  imports: [CommonModule, FormsModule],
  template: `
    <h2 class="page-title">Customers</h2>
    <div style="display:grid;grid-template-columns:1fr 300px;gap:16px;">
      <div class="card">
        <div class="toolbar">
          <input [(ngModel)]="searchTerm" placeholder="Search name / phone" (input)="search()"/>
          <button (click)="reload()">Reload</button>
        </div>
        <table>
          <thead><tr><th>Name</th><th>Phone</th><th>Email</th><th>Tier</th><th>Credit</th></tr></thead>
          <tbody>
            <tr *ngFor="let c of customers()">
              <td>{{ c.name }}</td><td>{{ c.phone }}</td><td>{{ c.email }}</td>
              <td>{{ c.customerTier }}</td><td>{{ c.creditBalance | number:'1.2-2' }}</td>
            </tr>
            <tr *ngIf="!customers().length"><td colspan="5" style="text-align:center;color:var(--subtext);padding:24px;">No customers</td></tr>
          </tbody>
        </table>
      </div>
      <div class="card">
        <h3>Add Customer</h3>
        <div class="form-row"><label>Name</label><input [(ngModel)]="newC.name"/></div>
        <div class="form-row"><label>Phone</label><input [(ngModel)]="newC.phone"/></div>
        <div class="form-row"><label>Email</label><input [(ngModel)]="newC.email"/></div>
        <div class="form-row"><label>Tax #</label><input [(ngModel)]="newC.taxNumber"/></div>
        <button class="primary" (click)="add()" style="width:100%;margin-top:8px;">Add</button>
        <p *ngIf="status" style="color:var(--green);margin-top:8px;">{{ status }}</p>
      </div>
    </div>
  `
})
export class CustomersComponent implements OnInit {
  customers = signal<any[]>([]);
  searchTerm = '';
  status = '';
  newC = { name: '', phone: '', email: '', taxNumber: '' };
  constructor(private svc: CustomersService) {}
  ngOnInit() { this.reload(); }
  reload() { this.svc.getAll().subscribe({ next: r => this.customers.set(r), error: () => this.customers.set([]) }); }
  search() {
    if (!this.searchTerm.trim()) return this.reload();
    this.svc.search(this.searchTerm).subscribe({ next: r => this.customers.set(r), error: () => {} });
  }
  add() {
    if (!this.newC.name) { this.status = 'Name required'; return; }
    this.svc.create(this.newC).subscribe({
      next: () => { this.status = 'Saved'; this.reload(); this.newC = { name: '', phone: '', email: '', taxNumber: '' }; },
      error: () => this.status = 'Save failed'
    });
  }
}
