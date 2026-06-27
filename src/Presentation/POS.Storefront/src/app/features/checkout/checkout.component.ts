import { Component, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { Router } from '@angular/router';
import { TranslateModule } from '@ngx-translate/core';
import { CartService } from '../../core/services/cart.service';

@Component({
  selector: 'shop-checkout',
  standalone: true,
  imports: [CommonModule, FormsModule, TranslateModule],
  template: `
    <div class="container">
      <h1 class="page-title">{{ 'checkout.title' | translate }}</h1>

      <div class="layout">
        <div class="forms">
          <section class="card">
            <h3>{{ 'checkout.shippingAddress' | translate }}</h3>
            <div class="grid-2">
              <div class="field"><label>{{ 'checkout.fullName' | translate }}</label><input [(ngModel)]="addr.name"/></div>
              <div class="field"><label>{{ 'checkout.phone' | translate }}</label><input [(ngModel)]="addr.phone"/></div>
            </div>
            <div class="field"><label>{{ 'checkout.address' | translate }}</label><input [(ngModel)]="addr.address"/></div>
            <div class="grid-2">
              <div class="field"><label>{{ 'checkout.city' | translate }}</label><input [(ngModel)]="addr.city"/></div>
              <div class="field"><label>{{ 'checkout.country' | translate }}</label><input [(ngModel)]="addr.country"/></div>
            </div>
          </section>

          <section class="card">
            <h3>{{ 'checkout.paymentMethod' | translate }}</h3>
            <label class="pay-opt" [class.active]="method === 'cash'">
              <input type="radio" name="m" value="cash" [(ngModel)]="method"/>
              <span>💵 {{ 'checkout.cash' | translate }}</span>
            </label>
            <label class="pay-opt" [class.active]="method === 'card'">
              <input type="radio" name="m" value="card" [(ngModel)]="method"/>
              <span>💳 {{ 'checkout.card' | translate }}</span>
            </label>
            <label class="pay-opt" [class.active]="method === 'wallet'">
              <input type="radio" name="m" value="wallet" [(ngModel)]="method"/>
              <span>📱 {{ 'checkout.wallet' | translate }}</span>
            </label>
          </section>
        </div>

        <aside class="summary">
          <h3>{{ 'checkout.orderSummary' | translate }}</h3>
          <div class="line" *ngFor="let l of cart.lines()">
            <span>{{ l.product.name }} × {{ l.quantity }}</span>
            <strong>{{ (l.product.price * l.quantity) | number:'1.2-2' }}</strong>
          </div>
          <hr/>
          <div class="row"><span>{{ 'cart.subtotal' | translate }}</span><strong>{{ cart.subTotal() | number:'1.2-2' }}</strong></div>
          <div class="row"><span>{{ 'cart.shipping' | translate }}</span><strong>{{ cart.shipping() === 0 ? 'FREE' : (cart.shipping() | number:'1.2-2') }}</strong></div>
          <div class="row"><span>{{ 'cart.tax' | translate }}</span><strong>{{ cart.tax() | number:'1.2-2' }}</strong></div>
          <div class="row total"><span>{{ 'cart.total' | translate }}</span><strong>{{ cart.total() | number:'1.2-2' }} SAR</strong></div>
          <button class="btn-primary" (click)="placeOrder()" [disabled]="!isValid()">{{ 'checkout.placeOrder' | translate }}</button>
          <p *ngIf="status" class="status">{{ status }}</p>
        </aside>
      </div>
    </div>
  `,
  styles: [`
    .page-title { padding: 24px 0; font-size: 24px; font-weight: 700; }
    .layout { display: grid; grid-template-columns: 1fr 320px; gap: 16px; padding-bottom: 32px; }
    .card { background: white; border-radius: 6px; padding: 20px; margin-bottom: 16px; }
    .card h3 { margin-bottom: 16px; font-size: 16px; }
    .grid-2 { display: grid; grid-template-columns: 1fr 1fr; gap: 12px; }
    .field { margin-bottom: 12px; }
    .field label { display: block; font-size: 13px; color: var(--tr-subtext); margin-bottom: 6px; }
    .pay-opt {
      display: flex; align-items: center; gap: 12px;
      padding: 14px 16px;
      border: 1px solid var(--tr-border);
      border-radius: 6px;
      margin-bottom: 8px;
      cursor: pointer;
      transition: border-color .15s, background .15s;
      &.active { border-color: var(--tr-primary); background: #fff5ec; }
    }
    .summary { background: white; border-radius: 6px; padding: 20px; height: fit-content; position: sticky; top: 110px; }
    .summary h3 { margin-bottom: 16px; }
    .summary .line { display: flex; justify-content: space-between; padding: 4px 0; font-size: 13px; color: var(--tr-subtext); }
    .summary hr { margin: 12px 0; border: none; border-top: 1px solid var(--tr-border); }
    .summary .row { display: flex; justify-content: space-between; padding: 4px 0; font-size: 14px; }
    .summary .total { border-top: 1px solid var(--tr-border); margin-top: 8px; padding-top: 12px; font-size: 18px; }
    .summary .btn-primary { width: 100%; margin-top: 16px; }
    .summary .btn-primary:disabled { opacity: .5; cursor: not-allowed; }
    .status { margin-top: 12px; color: var(--tr-success); text-align: center; }
    @media (max-width: 800px) { .layout, .grid-2 { grid-template-columns: 1fr; } }
  `]
})
export class CheckoutComponent {
  addr = { name: '', phone: '', address: '', city: 'Riyadh', country: 'Saudi Arabia' };
  method: 'cash' | 'card' | 'wallet' = 'cash';
  status = '';
  protected readonly cart = inject(CartService);
  private readonly router = inject(Router);

  isValid(): boolean {
    return !!(this.addr.name && this.addr.phone && this.addr.address && this.cart.lines().length);
  }

  placeOrder(): void {
    if (!this.isValid()) return;
    this.status = '✓ Order placed successfully! Confirmation will be sent to you shortly.';
    this.cart.clear();
    setTimeout(() => this.router.navigate(['/account']), 2000);
  }
}
