import { Component, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { Router, RouterLink } from '@angular/router';
import { TranslateModule } from '@ngx-translate/core';
import { CartService } from '../../core/services/cart.service';
import { LanguageService } from '../../core/services/language.service';

@Component({
  selector: 'shop-cart',
  standalone: true,
  imports: [CommonModule, FormsModule, RouterLink, TranslateModule],
  template: `
    <div class="container">
      <h1 class="page-title">{{ 'cart.title' | translate }}</h1>

      <div *ngIf="cart.lines().length === 0" class="empty">
        <div class="empty-icon">🛒</div>
        <p>{{ 'cart.empty' | translate }}</p>
        <a routerLink="/" class="btn-primary">{{ 'cart.startShopping' | translate }}</a>
      </div>

      <div class="layout" *ngIf="cart.lines().length > 0">
        <div class="lines">
          <div class="line" *ngFor="let l of cart.lines()">
            <img [src]="l.product.imageUrl" [alt]="displayName(l.product)"/>
            <div class="info">
              <div class="brand">{{ l.product.brand }}</div>
              <div class="name">{{ displayName(l.product) }}</div>
              <button class="remove" (click)="cart.remove(l.product.id)">✕ {{ 'cart.remove' | translate }}</button>
            </div>
            <div class="qty">
              <button (click)="cart.setQuantity(l.product.id, l.quantity - 1)">−</button>
              <span>{{ l.quantity }}</span>
              <button (click)="cart.setQuantity(l.product.id, l.quantity + 1)">+</button>
            </div>
            <div class="line-total">{{ (l.product.price * l.quantity) | number:'1.2-2' }} SAR</div>
          </div>
        </div>

        <aside class="summary">
          <h3>{{ 'checkout.orderSummary' | translate }}</h3>
          <div class="row"><span>{{ 'cart.subtotal' | translate }}</span><strong>{{ cart.subTotal() | number:'1.2-2' }}</strong></div>
          <div class="row"><span>{{ 'cart.shipping' | translate }}</span><strong>{{ cart.shipping() === 0 ? 'FREE' : (cart.shipping() | number:'1.2-2') }}</strong></div>
          <div class="row"><span>{{ 'cart.tax' | translate }}</span><strong>{{ cart.tax() | number:'1.2-2' }}</strong></div>
          <div class="row total"><span>{{ 'cart.total' | translate }}</span><strong>{{ cart.total() | number:'1.2-2' }} SAR</strong></div>
          <button class="btn-primary" (click)="router.navigate(['/checkout'])">{{ 'cart.checkout' | translate }}</button>
          <a routerLink="/" class="continue">← {{ 'cart.continueShopping' | translate }}</a>
        </aside>
      </div>
    </div>
  `,
  styles: [`
    .page-title { padding: 24px 0; font-size: 24px; font-weight: 700; }
    .empty { text-align: center; padding: 80px 16px; background: white; border-radius: 6px; }
    .empty-icon { font-size: 60px; margin-bottom: 16px; opacity: .3; }
    .empty p { font-size: 18px; color: var(--tr-subtext); margin-bottom: 24px; }
    .empty .btn-primary { display: inline-block; text-decoration: none; }

    .layout { display: grid; grid-template-columns: 1fr 320px; gap: 16px; }
    .lines { background: white; border-radius: 6px; padding: 8px; }
    .line {
      display: grid;
      grid-template-columns: 80px 1fr auto auto;
      gap: 16px;
      align-items: center;
      padding: 16px;
      border-bottom: 1px solid var(--tr-border);
      &:last-child { border-bottom: none; }
    }
    .line img { width: 80px; height: 80px; object-fit: cover; border-radius: 4px; }
    .brand { font-size: 12px; font-weight: 700; color: var(--tr-primary); }
    .name { font-size: 14px; margin: 4px 0; }
    .remove { font-size: 12px; color: var(--tr-subtext); padding: 0; &:hover { color: var(--tr-red); } }
    .qty { display: flex; align-items: center; border: 1px solid var(--tr-border); border-radius: 4px; }
    .qty button { padding: 6px 10px; }
    .qty span { padding: 0 12px; min-width: 24px; text-align: center; font-weight: 600; }
    .line-total { font-weight: 700; color: var(--tr-primary); min-width: 100px; text-align: right; }

    .summary { background: white; border-radius: 6px; padding: 20px; height: fit-content; position: sticky; top: 110px; }
    .summary h3 { margin-bottom: 16px; font-size: 16px; }
    .summary .row { display: flex; justify-content: space-between; padding: 8px 0; font-size: 14px; }
    .summary .total { border-top: 1px solid var(--tr-border); margin-top: 8px; padding-top: 12px; font-size: 18px; }
    .summary .btn-primary { width: 100%; margin-top: 16px; }
    .continue { display: block; text-align: center; margin-top: 12px; font-size: 13px; color: var(--tr-subtext); }

    @media (max-width: 800px) { .layout { grid-template-columns: 1fr; } .line { grid-template-columns: 60px 1fr; } .line img { width: 60px; height: 60px; } .qty, .line-total { grid-column: 1 / -1; } }
  `]
})
export class CartComponent {
  protected readonly cart = inject(CartService);
  protected readonly router = inject(Router);
  private readonly lang = inject(LanguageService);
  displayName(p: { name: string; nameAr: string }): string {
    return this.lang.currentLang() === 'ar' ? p.nameAr : p.name;
  }
}
