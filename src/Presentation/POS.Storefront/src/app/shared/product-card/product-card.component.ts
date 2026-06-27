import { Component, Input, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterLink } from '@angular/router';
import { TranslateModule } from '@ngx-translate/core';
import { ShopProduct } from '../../core/models/product.model';
import { CartService } from '../../core/services/cart.service';
import { LanguageService } from '../../core/services/language.service';

@Component({
  selector: 'shop-product-card',
  standalone: true,
  imports: [CommonModule, RouterLink, TranslateModule],
  template: `
    <a [routerLink]="['/p', product.id]" class="card">
      <div class="img-wrap">
        <img [src]="product.imageUrl" [alt]="displayName()" loading="lazy"/>
        <span class="sale-badge" *ngIf="product.discountPercent">-{{ product.discountPercent }}%</span>
      </div>
      <div class="info">
        <div class="brand">{{ product.brand }}</div>
        <div class="name">{{ displayName() }}</div>
        <div class="rating" *ngIf="product.rating">
          <span class="stars">{{ stars() }}</span>
          <span class="count">({{ product.reviewCount | number }})</span>
        </div>
        <div class="prices">
          <span class="original" *ngIf="product.originalPrice && product.originalPrice > product.price">
            {{ product.originalPrice | number:'1.2-2' }}
          </span>
          <span class="price">{{ product.price | number:'1.2-2' }} SAR</span>
        </div>
        <div class="badges">
          <span class="badge-free" *ngIf="product.freeShipping">{{ 'product.freeShipping' | translate }}</span>
        </div>
      </div>
      <button class="add" (click)="add($event)">{{ 'product.addToCart' | translate }}</button>
    </a>
  `,
  styles: [`
    .card {
      display: block;
      background: white;
      border: 1px solid var(--tr-border);
      border-radius: 6px;
      overflow: hidden;
      position: relative;
      transition: box-shadow .15s, transform .15s;
      &:hover { box-shadow: var(--tr-shadow-hover); transform: translateY(-2px); }
      &:hover .add { opacity: 1; transform: translateY(0); }
    }
    .img-wrap {
      aspect-ratio: 1;
      position: relative;
      background: #f4f4f4;
      img { width: 100%; height: 100%; object-fit: cover; }
    }
    .sale-badge {
      position: absolute;
      top: 8px; left: 8px;
      background: var(--tr-red); color: white;
      padding: 4px 8px; border-radius: 2px;
      font-size: 12px; font-weight: 700;
    }
    :host-context(.rtl) .sale-badge { left: auto; right: 8px; }
    .info { padding: 10px 12px 14px; }
    .brand { font-size: 12px; font-weight: 700; color: var(--tr-text); }
    .name { font-size: 13px; color: var(--tr-text); margin: 4px 0; min-height: 36px; overflow: hidden; display: -webkit-box; -webkit-line-clamp: 2; -webkit-box-orient: vertical; }
    .rating { display: flex; align-items: center; gap: 4px; margin: 4px 0; }
    .stars { color: var(--tr-accent); font-size: 13px; }
    .count { font-size: 11px; color: var(--tr-subtext); }
    .prices { display: flex; align-items: baseline; gap: 8px; margin-top: 6px; }
    .original { font-size: 12px; color: var(--tr-subtext); text-decoration: line-through; }
    .price { font-size: 16px; font-weight: 700; color: var(--tr-primary); }
    .badges { margin-top: 4px; }
    .add {
      opacity: 0; transform: translateY(4px);
      position: absolute; left: 8px; right: 8px; bottom: 8px;
      background: var(--tr-primary); color: white;
      padding: 8px; border-radius: 4px;
      font-weight: 600; font-size: 13px;
      transition: opacity .15s, transform .15s, background .15s;
      &:hover { background: var(--tr-primary-dark); }
    }
  `]
})
export class ProductCardComponent {
  @Input({ required: true }) product!: ShopProduct;
  private readonly cart = inject(CartService);
  private readonly lang = inject(LanguageService);

  displayName(): string {
    return this.lang.currentLang() === 'ar' ? this.product.nameAr : this.product.name;
  }

  stars(): string {
    const full = Math.round(this.product.rating);
    return '★'.repeat(full) + '☆'.repeat(5 - full);
  }

  add(e: Event): void {
    e.preventDefault();
    e.stopPropagation();
    this.cart.add(this.product, 1);
  }
}
