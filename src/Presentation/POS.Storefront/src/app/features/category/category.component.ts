import { Component, OnInit, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ActivatedRoute } from '@angular/router';
import { TranslateModule } from '@ngx-translate/core';
import { ShopProduct } from '../../core/models/product.model';
import { CatalogService } from '../../core/services/catalog.service';
import { ProductCardComponent } from '../../shared/product-card/product-card.component';

@Component({
  selector: 'shop-category',
  standalone: true,
  imports: [CommonModule, TranslateModule, ProductCardComponent],
  template: `
    <div class="container">
      <nav class="breadcrumb">Home › <strong>{{ slug() | titlecase }}</strong></nav>

      <div class="layout">
        <aside class="filters">
          <div class="filter-block">
            <h4>Price</h4>
            <label><input type="checkbox"/> Under 50 SAR</label>
            <label><input type="checkbox"/> 50 – 150 SAR</label>
            <label><input type="checkbox"/> 150 – 300 SAR</label>
            <label><input type="checkbox"/> 300+ SAR</label>
          </div>
          <div class="filter-block">
            <h4>Rating</h4>
            <label><input type="checkbox"/> ★★★★★</label>
            <label><input type="checkbox"/> ★★★★ &amp; up</label>
            <label><input type="checkbox"/> ★★★ &amp; up</label>
          </div>
          <div class="filter-block">
            <h4>Shipping</h4>
            <label><input type="checkbox"/> {{ 'product.freeShipping' | translate }}</label>
            <label><input type="checkbox"/> {{ 'product.fastDelivery' | translate }}</label>
          </div>
        </aside>

        <main>
          <div class="results-head">
            <span>{{ products().length }} results</span>
            <select>
              <option>Most popular</option>
              <option>Price: Low to High</option>
              <option>Price: High to Low</option>
              <option>Newest</option>
              <option>Best rated</option>
            </select>
          </div>
          <div class="grid">
            <shop-product-card *ngFor="let p of products()" [product]="p" />
          </div>
          <div *ngIf="!products().length" class="empty">No products in this category yet.</div>
        </main>
      </div>
    </div>
  `,
  styles: [`
    .breadcrumb { padding: 16px 0; font-size: 13px; color: var(--tr-subtext); }
    .layout { display: grid; grid-template-columns: 240px 1fr; gap: 16px; padding-bottom: 24px; }
    aside { background: white; border-radius: 6px; padding: 16px; height: fit-content; }
    .filter-block { margin-bottom: 20px; }
    .filter-block h4 { font-size: 13px; font-weight: 700; margin-bottom: 8px; }
    .filter-block label { display: block; font-size: 13px; padding: 4px 0; cursor: pointer; }
    .results-head { display: flex; justify-content: space-between; align-items: center; padding: 8px 0 16px; font-size: 13px; }
    .results-head select { width: auto; padding: 6px 10px; }
    .grid {
      display: grid;
      grid-template-columns: repeat(4, 1fr);
      gap: 12px;
    }
    .empty { text-align: center; padding: 60px; color: var(--tr-subtext); }
    @media (max-width: 900px) { .layout { grid-template-columns: 1fr; } .grid { grid-template-columns: repeat(2, 1fr); } }
  `]
})
export class CategoryComponent implements OnInit {
  slug = signal('all');
  products = signal<ShopProduct[]>([]);
  constructor(private route: ActivatedRoute, private catalog: CatalogService) {}
  ngOnInit() {
    this.route.paramMap.subscribe(p => {
      const s = p.get('slug') ?? 'all';
      this.slug.set(s);
      const obs = s === 'all' ? this.catalog.getAll() : this.catalog.byCategory(s);
      obs.subscribe(r => this.products.set(r));
    });
  }
}
