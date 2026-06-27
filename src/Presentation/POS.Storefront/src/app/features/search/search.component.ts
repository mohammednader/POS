import { Component, OnInit, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ActivatedRoute } from '@angular/router';
import { TranslateModule } from '@ngx-translate/core';
import { ShopProduct } from '../../core/models/product.model';
import { CatalogService } from '../../core/services/catalog.service';
import { ProductCardComponent } from '../../shared/product-card/product-card.component';

@Component({
  selector: 'shop-search',
  standalone: true,
  imports: [CommonModule, TranslateModule, ProductCardComponent],
  template: `
    <div class="container">
      <h1 class="page-title">Search results for "{{ term() }}"</h1>
      <p class="count">{{ products().length }} results</p>
      <div class="grid">
        <shop-product-card *ngFor="let p of products()" [product]="p" />
      </div>
      <div *ngIf="!products().length" class="empty">No products match your search.</div>
    </div>
  `,
  styles: [`
    .page-title { padding: 24px 0 4px; font-size: 22px; font-weight: 700; }
    .count { padding-bottom: 16px; color: var(--tr-subtext); font-size: 13px; }
    .grid { display: grid; grid-template-columns: repeat(5, 1fr); gap: 12px; padding-bottom: 32px; }
    .empty { text-align: center; padding: 60px; color: var(--tr-subtext); }
    @media (max-width: 1000px) { .grid { grid-template-columns: repeat(3, 1fr); } }
    @media (max-width: 600px) { .grid { grid-template-columns: repeat(2, 1fr); } }
  `]
})
export class SearchComponent implements OnInit {
  term = signal('');
  products = signal<ShopProduct[]>([]);
  constructor(private route: ActivatedRoute, private catalog: CatalogService) {}
  ngOnInit() {
    this.route.queryParamMap.subscribe(p => {
      const q = p.get('q') ?? '';
      this.term.set(q);
      this.catalog.search(q).subscribe(r => this.products.set(r));
    });
  }
}
