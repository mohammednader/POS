import { Component, OnInit, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { ProductsService, ProductDto } from '../../core/services/products.service';

@Component({
  selector: 'app-products',
  standalone: true,
  imports: [CommonModule, FormsModule],
  template: `
    <h2 class="page-title">Products &amp; Catalog</h2>
    <div class="toolbar">
      <input [(ngModel)]="searchTerm" placeholder="Search SKU / name / barcode..." (input)="onSearch()"/>
      <button class="primary" (click)="reload()">Reload</button>
    </div>
    <div class="card">
      <table>
        <thead><tr><th>SKU</th><th>Name</th><th>Cost</th><th>Price</th><th>Tax</th><th>Active</th></tr></thead>
        <tbody>
          <tr *ngFor="let p of products()">
            <td>{{ p.sku }}</td>
            <td>{{ p.name }}</td>
            <td>{{ p.costPrice | number:'1.2-2' }}</td>
            <td>{{ p.sellingPrice | number:'1.2-2' }}</td>
            <td>{{ p.taxRate | percent }}</td>
            <td>{{ p.isActive ? '✔' : '✖' }}</td>
          </tr>
          <tr *ngIf="!products().length"><td colspan="6" style="text-align:center;color:var(--subtext);padding:24px;">No products yet</td></tr>
        </tbody>
      </table>
    </div>
  `
})
export class ProductsComponent implements OnInit {
  searchTerm = '';
  products = signal<ProductDto[]>([]);
  constructor(private svc: ProductsService) {}
  ngOnInit() { this.reload(); }
  reload() { this.svc.getAll().subscribe({ next: r => this.products.set(r), error: () => this.products.set([]) }); }
  onSearch() {
    if (!this.searchTerm.trim()) return this.reload();
    this.svc.search(this.searchTerm).subscribe({ next: r => this.products.set(r), error: () => {} });
  }
}
