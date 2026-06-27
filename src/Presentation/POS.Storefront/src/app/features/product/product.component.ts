import { Component, OnInit, inject, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { ActivatedRoute, Router } from '@angular/router';
import { TranslateModule } from '@ngx-translate/core';
import { ShopProduct } from '../../core/models/product.model';
import { CatalogService } from '../../core/services/catalog.service';
import { CartService } from '../../core/services/cart.service';
import { LanguageService } from '../../core/services/language.service';

@Component({
  selector: 'shop-product',
  standalone: true,
  imports: [CommonModule, FormsModule, TranslateModule],
  template: `
    <div class="container" *ngIf="product() as p">
      <nav class="breadcrumb">Home › {{ p.category | titlecase }} › <strong>{{ displayName(p) }}</strong></nav>

      <div class="layout">
        <div class="gallery">
          <div class="main-img"><img [src]="p.imageUrl" [alt]="displayName(p)"/></div>
          <div class="thumbs">
            <img [src]="p.imageUrl + '?1'" alt=""/>
            <img [src]="p.imageUrl + '?2'" alt=""/>
            <img [src]="p.imageUrl + '?3'" alt=""/>
          </div>
        </div>

        <div class="info">
          <div class="brand">{{ p.brand }}</div>
          <h1>{{ displayName(p) }}</h1>
          <div class="rating">
            <span class="stars">{{ stars(p) }}</span>
            <span class="count">({{ p.reviewCount | number }} {{ 'product.reviews' | translate }})</span>
          </div>

          <div class="price-block">
            <span class="orig" *ngIf="p.originalPrice && p.originalPrice > p.price">{{ p.originalPrice | number:'1.2-2' }} SAR</span>
            <div>
              <span class="price">{{ p.price | number:'1.2-2' }} SAR</span>
              <span class="sale" *ngIf="p.discountPercent">-{{ p.discountPercent }}%</span>
            </div>
          </div>

          <div class="meta">
            <span *ngIf="p.freeShipping">🚚 {{ 'product.freeShipping' | translate }}</span>
            <span>⚡ {{ 'product.fastDelivery' | translate }}</span>
            <span [class.in]="p.inStock" [class.out]="!p.inStock">{{ (p.inStock ? 'product.inStock' : 'product.outOfStock') | translate }}</span>
          </div>

          <div class="qty-block">
            <label>{{ 'product.quantity' | translate }}</label>
            <div class="qty">
              <button (click)="qty = Math.max(1, qty - 1)">−</button>
              <input type="number" [(ngModel)]="qty" min="1"/>
              <button (click)="qty = qty + 1">+</button>
            </div>
          </div>

          <div class="actions">
            <button class="btn-primary" (click)="addToCart()">{{ 'product.addToCart' | translate }}</button>
            <button class="btn-outline" (click)="buyNow()">{{ 'product.buyNow' | translate }}</button>
          </div>

          <div class="sold-by">{{ 'product.soldBy' | translate }}: <strong>{{ p.brand }} Official Store</strong></div>
        </div>
      </div>

      <div class="tabs">
        <div class="tab-head">
          <button [class.active]="tab() === 'desc'" (click)="tab.set('desc')">{{ 'product.description' | translate }}</button>
          <button [class.active]="tab() === 'spec'" (click)="tab.set('spec')">{{ 'product.specifications' | translate }}</button>
          <button [class.active]="tab() === 'rev'"  (click)="tab.set('rev')">{{ 'product.reviews' | translate }}</button>
        </div>
        <div class="tab-body" *ngIf="tab() === 'desc'">
          <p>Premium quality product from {{ p.brand }}. Carefully selected and tested to meet our high standards. Free returns within 14 days.</p>
        </div>
        <div class="tab-body" *ngIf="tab() === 'spec'">
          <table class="spec">
            <tr><th>SKU</th><td>{{ p.sku }}</td></tr>
            <tr><th>Brand</th><td>{{ p.brand }}</td></tr>
            <tr><th>Category</th><td>{{ p.category }}</td></tr>
          </table>
        </div>
        <div class="tab-body" *ngIf="tab() === 'rev'">
          <div class="review-summary">
            <div class="big-rating">{{ p.rating | number:'1.1-1' }} <small>/ 5</small></div>
            <div>Based on {{ p.reviewCount | number }} reviews</div>
          </div>
        </div>
      </div>
    </div>
    <div *ngIf="!product()" class="container" style="padding:60px;text-align:center;">Product not found</div>
  `,
  styles: [`
    .breadcrumb { padding: 16px 0; font-size: 13px; color: var(--tr-subtext); }
    .layout { display: grid; grid-template-columns: 1fr 1.2fr; gap: 32px; background: white; padding: 24px; border-radius: 6px; }
    .main-img { aspect-ratio: 1; background: #f4f4f4; border-radius: 6px; overflow: hidden; }
    .main-img img { width: 100%; height: 100%; object-fit: cover; }
    .thumbs { display: grid; grid-template-columns: repeat(4, 1fr); gap: 8px; margin-top: 12px; }
    .thumbs img { width: 100%; aspect-ratio: 1; object-fit: cover; border: 1px solid var(--tr-border); border-radius: 4px; cursor: pointer; }
    .brand { font-size: 14px; font-weight: 700; color: var(--tr-primary); margin-bottom: 8px; }
    h1 { font-size: 22px; margin-bottom: 12px; line-height: 1.4; }
    .rating { display: flex; gap: 8px; align-items: center; margin-bottom: 16px; }
    .stars { color: var(--tr-accent); }
    .count { color: var(--tr-subtext); font-size: 13px; }
    .price-block { padding: 16px 0; border-bottom: 1px solid var(--tr-border); margin-bottom: 16px; }
    .orig { color: var(--tr-subtext); text-decoration: line-through; font-size: 14px; }
    .price { font-size: 32px; font-weight: 800; color: var(--tr-primary); }
    .sale { background: var(--tr-red); color: white; padding: 4px 8px; border-radius: 4px; margin-left: 12px; font-weight: 700; }
    .meta { display: flex; gap: 16px; flex-wrap: wrap; margin-bottom: 20px; font-size: 13px; color: var(--tr-subtext); }
    .meta .in { color: var(--tr-success); font-weight: 700; }
    .meta .out { color: var(--tr-red); font-weight: 700; }
    .qty-block { margin-bottom: 20px; }
    .qty-block label { display: block; font-weight: 600; margin-bottom: 8px; }
    .qty { display: inline-flex; align-items: center; border: 1px solid var(--tr-border); border-radius: 4px; overflow: hidden; }
    .qty button { padding: 10px 14px; background: #f8f8f8; }
    .qty input { width: 60px; text-align: center; border: none; padding: 10px; }
    .actions { display: flex; gap: 8px; margin-bottom: 16px; }
    .actions .btn-primary, .actions .btn-outline { flex: 1; }
    .sold-by { padding: 12px 16px; background: #fafafa; border-radius: 4px; font-size: 13px; }
    .tabs { background: white; margin-top: 16px; border-radius: 6px; padding: 16px; }
    .tab-head { display: flex; gap: 4px; border-bottom: 1px solid var(--tr-border); margin-bottom: 16px; }
    .tab-head button { padding: 10px 20px; border-bottom: 2px solid transparent; font-weight: 600; color: var(--tr-subtext); }
    .tab-head button.active { color: var(--tr-primary); border-bottom-color: var(--tr-primary); }
    .spec { width: 100%; }
    .spec th { text-align: left; padding: 8px 12px; background: #fafafa; width: 150px; }
    .spec td { padding: 8px 12px; }
    .review-summary { text-align: center; padding: 20px; }
    .big-rating { font-size: 48px; font-weight: 800; color: var(--tr-primary); }
    .big-rating small { font-size: 18px; color: var(--tr-subtext); }
    @media (max-width: 800px) { .layout { grid-template-columns: 1fr; } }
  `]
})
export class ProductComponent implements OnInit {
  readonly Math = Math;
  product = signal<ShopProduct | undefined>(undefined);
  qty = 1;
  tab = signal<'desc' | 'spec' | 'rev'>('desc');
  private readonly lang = inject(LanguageService);
  constructor(private route: ActivatedRoute, private router: Router,
              private catalog: CatalogService, private cart: CartService) {}

  ngOnInit() {
    this.route.paramMap.subscribe(p => {
      const id = p.get('id');
      if (id) this.catalog.getById(id).subscribe(r => this.product.set(r));
    });
  }

  displayName(p: ShopProduct): string { return this.lang.currentLang() === 'ar' ? p.nameAr : p.name; }
  stars(p: ShopProduct): string { const f = Math.round(p.rating); return '★'.repeat(f) + '☆'.repeat(5 - f); }
  addToCart(): void { const p = this.product(); if (p) this.cart.add(p, this.qty); }
  buyNow(): void { this.addToCart(); this.router.navigate(['/cart']); }
}
