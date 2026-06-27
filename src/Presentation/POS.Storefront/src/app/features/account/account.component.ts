import { Component, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { TranslateModule } from '@ngx-translate/core';

@Component({
  selector: 'shop-account',
  standalone: true,
  imports: [CommonModule, FormsModule, TranslateModule],
  template: `
    <div class="container">
      <h1 class="page-title">{{ 'account.title' | translate }}</h1>

      <div class="layout">
        <aside class="menu">
          <a [class.active]="tab() === 'profile'" (click)="tab.set('profile')">👤 {{ 'account.profile' | translate }}</a>
          <a [class.active]="tab() === 'orders'"  (click)="tab.set('orders')">📦 {{ 'account.orderHistory' | translate }}</a>
          <a [class.active]="tab() === 'address'" (click)="tab.set('address')">📍 {{ 'account.addresses' | translate }}</a>
          <a [class.active]="tab() === 'wish'"    (click)="tab.set('wish')">❤ {{ 'account.wishlist' | translate }}</a>
          <a class="logout">⎋ {{ 'nav.logout' | translate }}</a>
        </aside>

        <main class="content card" *ngIf="tab() === 'profile'">
          <h3>{{ 'account.profile' | translate }}</h3>
          <div class="grid-2">
            <div class="field"><label>{{ 'checkout.fullName' | translate }}</label><input value="Guest User"/></div>
            <div class="field"><label>{{ 'checkout.phone' | translate }}</label><input value="+966500000000"/></div>
          </div>
          <div class="field"><label>Email</label><input value="user@example.com"/></div>
          <button class="btn-primary">Save changes</button>
        </main>

        <main class="content card" *ngIf="tab() === 'orders'">
          <h3>{{ 'account.orderHistory' | translate }}</h3>
          <div class="empty">{{ 'account.noOrders' | translate }}</div>
        </main>

        <main class="content card" *ngIf="tab() === 'address'">
          <h3>{{ 'account.addresses' | translate }}</h3>
          <div class="address-card">
            <strong>Home</strong>
            <p>King Fahd Road, Riyadh, Saudi Arabia</p>
            <small>📞 +966 500 000 000</small>
          </div>
        </main>

        <main class="content card" *ngIf="tab() === 'wish'">
          <h3>{{ 'account.wishlist' | translate }}</h3>
          <div class="empty">No items in your wishlist yet</div>
        </main>
      </div>
    </div>
  `,
  styles: [`
    .page-title { padding: 24px 0; font-size: 24px; font-weight: 700; }
    .layout { display: grid; grid-template-columns: 240px 1fr; gap: 16px; padding-bottom: 32px; }
    .menu { background: white; border-radius: 6px; padding: 12px; height: fit-content; }
    .menu a {
      display: block; padding: 12px 14px; border-radius: 4px;
      font-size: 14px; cursor: pointer; color: var(--tr-text);
      &:hover { background: #fff5ec; }
      &.active { background: var(--tr-primary); color: white; font-weight: 600; }
      &.logout { margin-top: 12px; color: var(--tr-red); border-top: 1px solid var(--tr-border); padding-top: 16px; }
    }
    .card { background: white; padding: 24px; border-radius: 6px; }
    h3 { margin-bottom: 16px; font-size: 18px; }
    .grid-2 { display: grid; grid-template-columns: 1fr 1fr; gap: 12px; }
    .field { margin-bottom: 12px; }
    .field label { display: block; font-size: 13px; color: var(--tr-subtext); margin-bottom: 6px; }
    .empty { text-align: center; padding: 60px; color: var(--tr-subtext); }
    .address-card { padding: 16px; border: 1px solid var(--tr-border); border-radius: 6px; }
    .address-card strong { display: block; margin-bottom: 4px; }
    .address-card p { color: var(--tr-text); margin-bottom: 4px; }
    .address-card small { color: var(--tr-subtext); }
    @media (max-width: 800px) { .layout { grid-template-columns: 1fr; } }
  `]
})
export class AccountComponent {
  tab = signal<'profile' | 'orders' | 'address' | 'wish'>('profile');
}
