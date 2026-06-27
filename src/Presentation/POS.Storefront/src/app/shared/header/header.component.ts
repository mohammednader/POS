import { Component, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { Router, RouterLink } from '@angular/router';
import { TranslateModule } from '@ngx-translate/core';
import { CartService } from '../../core/services/cart.service';
import { LanguageService } from '../../core/services/language.service';

@Component({
  selector: 'shop-header',
  standalone: true,
  imports: [CommonModule, FormsModule, RouterLink, TranslateModule],
  template: `
    <div class="topbar">
      <div class="container topbar-row">
        <div class="left">
          <span>📞 +966 800 000 0000</span>
          <span>📍 Riyadh</span>
        </div>
        <div class="right">
          <button (click)="lang.toggle()" class="link">{{ lang.currentLang() === 'en' ? 'العربية' : 'English' }}</button>
          <span class="dot">·</span>
          <a routerLink="/account" class="link">{{ 'nav.account' | translate }}</a>
          <span class="dot">·</span>
          <a routerLink="/account" class="link">{{ 'nav.orders' | translate }}</a>
        </div>
      </div>
    </div>

    <header class="main">
      <div class="container main-row">
        <a routerLink="/" class="logo">{{ 'brand' | translate }}</a>

        <div class="search">
          <input
            type="text"
            [(ngModel)]="searchTerm"
            (keyup.enter)="onSearch()"
            [placeholder]="'search' | translate" />
          <button (click)="onSearch()" class="search-btn" aria-label="Search">
            🔍
          </button>
        </div>

        <div class="actions">
          <a routerLink="/account" class="action">
            <span class="icon">👤</span>
            <span class="text">{{ 'nav.login' | translate }}</span>
          </a>
          <a routerLink="/account" class="action">
            <span class="icon">❤</span>
            <span class="text">{{ 'nav.favorites' | translate }}</span>
          </a>
          <a routerLink="/cart" class="action cart">
            <span class="icon">🛒</span>
            <span class="text">{{ 'nav.cart' | translate }}</span>
            <span class="badge" *ngIf="cart.itemCount() > 0">{{ cart.itemCount() }}</span>
          </a>
        </div>
      </div>
    </header>

    <nav class="cat-nav">
      <div class="container">
        <a routerLink="/c/all">{{ 'categories.all' | translate }}</a>
        <a routerLink="/c/electronics">{{ 'categories.electronics' | translate }}</a>
        <a routerLink="/c/fashion">{{ 'categories.fashion' | translate }}</a>
        <a routerLink="/c/home">{{ 'categories.home' | translate }}</a>
        <a routerLink="/c/sports">{{ 'categories.sports' | translate }}</a>
        <a routerLink="/c/beverages">{{ 'categories.beverages' | translate }}</a>
        <a routerLink="/c/bakery">{{ 'categories.bakery' | translate }}</a>
        <a routerLink="/c/snacks">{{ 'categories.snacks' | translate }}</a>
        <a routerLink="/c/dairy">{{ 'categories.dairy' | translate }}</a>
      </div>
    </nav>
  `,
  styles: [`
    .topbar { background: var(--tr-dark); color: #ddd; font-size: 12px; padding: 6px 0; }
    .topbar-row { display: flex; justify-content: space-between; }
    .topbar .left span, .topbar .right .link { margin: 0 8px; color: #ddd; }
    .topbar .dot { color: #555; }
    .topbar .link { background: none; border: none; cursor: pointer; }

    header.main { background: var(--tr-white); box-shadow: var(--tr-shadow); position: sticky; top: 0; z-index: 50; }
    .main-row { display: flex; align-items: center; gap: 20px; padding: 14px 0; }

    .logo {
      font-size: 26px;
      font-weight: 800;
      color: var(--tr-primary);
      letter-spacing: -.5px;
      flex-shrink: 0;
    }

    .search {
      flex: 1;
      position: relative;
      max-width: 700px;
    }
    .search input {
      padding: 12px 48px 12px 16px;
      border: 1px solid var(--tr-border);
      border-radius: 4px;
      font-size: 14px;
    }
    .search-btn {
      position: absolute;
      right: 4px; top: 4px;
      width: 40px; height: 40px;
      background: var(--tr-primary);
      color: white;
      border-radius: 4px;
      font-size: 16px;
    }
    :host-context(.rtl) .search-btn { right: auto; left: 4px; }
    :host-context(.rtl) .search input { padding: 12px 16px 12px 48px; }

    .actions { display: flex; gap: 8px; }
    .action {
      display: flex;
      flex-direction: column;
      align-items: center;
      gap: 2px;
      padding: 8px 14px;
      border-radius: 4px;
      font-size: 12px;
      color: var(--tr-text);
      position: relative;
      transition: background .15s;
      &:hover { background: #fff5ec; color: var(--tr-primary); }
      .icon { font-size: 20px; }
      .text { font-weight: 600; }
    }
    .action .badge {
      position: absolute;
      top: 2px; right: 6px;
      background: var(--tr-primary);
      color: white;
      border-radius: 999px;
      padding: 2px 6px;
      font-size: 10px;
      font-weight: 700;
    }

    .cat-nav { background: white; border-bottom: 1px solid var(--tr-border); border-top: 1px solid var(--tr-border); }
    .cat-nav .container { display: flex; gap: 0; overflow-x: auto; }
    .cat-nav a {
      padding: 14px 18px;
      font-size: 13px;
      font-weight: 600;
      color: var(--tr-text);
      white-space: nowrap;
      transition: color .15s;
      &:hover { color: var(--tr-primary); }
    }
  `]
})
export class HeaderComponent {
  searchTerm = '';
  protected readonly cart = inject(CartService);
  protected readonly lang = inject(LanguageService);
  private readonly router = inject(Router);

  onSearch(): void {
    if (!this.searchTerm.trim()) return;
    this.router.navigate(['/search'], { queryParams: { q: this.searchTerm } });
  }
}
