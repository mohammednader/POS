import { Component, OnInit, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { WarehousesService } from '../../core/services/warehouses.service';

@Component({
  selector: 'app-warehouses',
  standalone: true,
  imports: [CommonModule, FormsModule],
  template: `
    <h2 class="page-title">Warehouses</h2>
    <div style="display:grid;grid-template-columns:1fr 300px;gap:16px;">
      <div class="card">
        <table>
          <thead><tr><th>Code</th><th>Name</th><th>Type</th><th>Active</th></tr></thead>
          <tbody>
            <tr *ngFor="let w of warehouses()">
              <td>{{ w.code }}</td><td>{{ w.name }}</td><td>{{ w.type }}</td><td>{{ w.isActive ? '✔' : '✖' }}</td>
            </tr>
            <tr *ngIf="!warehouses().length"><td colspan="4" style="text-align:center;color:var(--subtext);padding:24px;">No warehouses</td></tr>
          </tbody>
        </table>
      </div>
      <div class="card">
        <h3>Add Warehouse</h3>
        <div class="form-row"><label>Code</label><input [(ngModel)]="newW.code"/></div>
        <div class="form-row"><label>Name</label><input [(ngModel)]="newW.name"/></div>
        <div class="form-row"><label>Type</label>
          <select [(ngModel)]="newW.type">
            <option value="BranchStore">Branch / Store</option>
            <option value="CentralDistribution">Central / Distribution</option>
            <option value="ProductionKitchen">Production / Kitchen</option>
            <option value="DamagedQuarantine">Damaged / Quarantine</option>
          </select>
        </div>
        <button class="primary" (click)="add()" style="width:100%;margin-top:8px;">Add</button>
        <p *ngIf="status" style="color:var(--green);margin-top:8px;">{{ status }}</p>
      </div>
    </div>
  `
})
export class WarehousesComponent implements OnInit {
  warehouses = signal<any[]>([]);
  status = '';
  newW = { code: '', name: '', type: 'BranchStore' };
  constructor(private svc: WarehousesService) {}
  ngOnInit() { this.reload(); }
  reload() { this.svc.getAll().subscribe({ next: r => this.warehouses.set(r), error: () => this.warehouses.set([]) }); }
  add() {
    if (!this.newW.code || !this.newW.name) { this.status = 'Code and name required'; return; }
    this.svc.create(this.newW).subscribe({
      next: () => { this.status = 'Saved'; this.reload(); this.newW = { code: '', name: '', type: 'BranchStore' }; },
      error: () => this.status = 'Save failed'
    });
  }
}
