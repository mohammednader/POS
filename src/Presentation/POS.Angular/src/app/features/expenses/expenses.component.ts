import { Component, OnInit, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { ExpensesService } from '../../core/services/expenses.service';

@Component({
  selector: 'app-expenses',
  standalone: true,
  imports: [CommonModule, FormsModule],
  template: `
    <h2 class="page-title">Expenses</h2>
    <div style="display:grid;grid-template-columns:1fr 320px;gap:16px;">
      <div class="card">
        <div class="toolbar">
          <input type="date" [(ngModel)]="from"/>
          <input type="date" [(ngModel)]="to"/>
          <button class="primary" (click)="load()">Load</button>
        </div>
        <table>
          <thead><tr><th>Date</th><th>Category</th><th>Cost Center</th><th>Method</th><th>Amount</th></tr></thead>
          <tbody>
            <tr *ngFor="let e of expenses()">
              <td>{{ e.expenseDate | date:'yyyy-MM-dd' }}</td>
              <td>{{ e.category }}</td>
              <td>{{ e.costCenter }}</td>
              <td>{{ e.paymentMethod }}</td>
              <td>{{ e.amount | number:'1.2-2' }}</td>
            </tr>
            <tr *ngIf="!expenses().length"><td colspan="5" style="text-align:center;color:var(--subtext);padding:24px;">No data</td></tr>
          </tbody>
        </table>
      </div>
      <div class="card">
        <h3>Add Expense</h3>
        <div class="form-row"><label>Category</label><input [(ngModel)]="newExp.category"/></div>
        <div class="form-row"><label>Cost Center</label><input [(ngModel)]="newExp.costCenter"/></div>
        <div class="form-row"><label>Amount</label><input type="number" [(ngModel)]="newExp.amount"/></div>
        <div class="form-row"><label>Payment Method</label>
          <select [(ngModel)]="newExp.paymentMethod">
            <option value="Cash">Cash</option>
            <option value="Card">Card</option>
            <option value="BankTransfer">Bank Transfer</option>
          </select>
        </div>
        <div class="form-row"><label>Notes</label><textarea [(ngModel)]="newExp.notes" rows="2"></textarea></div>
        <button class="primary" (click)="add()" style="width:100%;margin-top:8px;">Add Expense</button>
        <p *ngIf="status" style="color:var(--green);margin-top:8px;">{{ status }}</p>
      </div>
    </div>
  `
})
export class ExpensesComponent implements OnInit {
  from = new Date().toISOString().slice(0, 10);
  to = new Date().toISOString().slice(0, 10);
  expenses = signal<any[]>([]);
  status = '';
  newExp = { category: '', costCenter: '', amount: 0, paymentMethod: 'Cash', expenseDate: new Date().toISOString(), notes: '' };
  constructor(private svc: ExpensesService) {}
  ngOnInit() { this.load(); }
  load() { this.svc.getByDateRange(this.from, this.to).subscribe({ next: r => this.expenses.set(r), error: () => this.expenses.set([]) }); }
  add() {
    if (!this.newExp.category || this.newExp.amount <= 0) { this.status = 'Category and positive amount required.'; return; }
    this.svc.create(this.newExp).subscribe({
      next: () => { this.status = 'Saved'; this.load(); },
      error: () => this.status = 'Save failed'
    });
  }
}
