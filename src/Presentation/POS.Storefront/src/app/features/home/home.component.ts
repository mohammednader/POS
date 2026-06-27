import { Component, OnInit, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterLink } from '@angular/router';
import { TranslateModule } from '@ngx-translate/core';
import { ShopProduct } from '../../core/models/product.model';
import { CatalogService } from '../../core/services/catalog.service';
import { ProductCardComponent } from '../../shared/product-card/product-card.component';

@Component({
  selector: 'shop-home',
  standalone: true,
  imports: [CommonModule, RouterLink, TranslateModule, ProductCardComponent],
  template: `
    <section class="hero">
      <div class="container hero-grid">
        <a class="banner big">
          <div class="caption">
            <small>FLASH DEAL</small>
            <h2>Up to 50% off Electronics</h2>
            <span class="cta">{{ 'home.viewAll' | translate }} →</span>
          </div>
        </a>
        <div class="banner-stack">
          <a class="banner small green">
            <div class="caption"><small>NEW</small><h3>Fashion Spring</h3></div>
          </a>
          <a class="banner small purple">
            <div class="caption"><small>LIMITED</small><h3>Home Essentials</h3></div>
          </a>
        </div>
      </div>
    </section>

    <section class="features container">
      <div class="feat">🚚 <span>{{ 'home.freeShipping' | translate }}</span></div>
      <div class="feat">⚡ <span>{{ 'home.sameDay' | translate }}</span></div>
      <div class="feat">↩ <span>{{ 'home.easyReturns' | translate }}</span></div>
      <div class="feat">🔒 <span>{{ 'home.secure' | translate }}</span></div>
    </section>

    <section class="cats container">
      <a routerLink="/c/electronics" class="cat-tile" style="background:#fff3e6">📱<span>{{ 'categories.electronics' | translate }}</span></a>
      <a routerLink="/c/fashion"     class="cat-tile" style="background:#ffe6f0">👗<span>{{ 'categories.fashion' | translate }}</span></a>
      <a routerLink="/c/home"        class="cat-tile" style="background:#e6f4ff">🏠<span>{{ 'categories.home' | translate }}</span></a>
      <a routerLink="/c/sports"      class="cat-tile" style="background:#e8ffe6">⚽<span>{{ 'categories.sports' | translate }}</span></a>
      <a routerLink="/c/beverages"   class="cat-tile" style="background:#fff9e6">☕<span>{{ 'categories.beverages' | translate }}</span></a>
      <a routerLink="/c/bakery"      class="cat-tile" style="background:#fdebd0">🥐<span>{{ 'categories.bakery' | translate }}</span></a>
      <a routerLink="/c/snacks"      class="cat-tile" style="background:#fff5ec">🍫<span>{{ 'categories.snacks' | translate }}</span></a>
      <a routerLink="/c/dairy"       class="cat-tile" style="background:#f0f9ff">🥛<span>{{ 'categories.dairy' | translate }}</span></a>
    </section>

    <section class="row container">
      <div class="row-head">
        <h2>⚡ {{ 'home.flashSale' | translate }}</h2>
        <span class="countdown">{{ 'home.ending' | translate }}: 02 : 14 : 39</span>
      </div>
      <div class="grid">
        <shop-product-card *ngFor="let p of flashSale()" [product]="p" />
      </div>
    </section>

    <section class="row container">
      <div class="row-head">
        <h2>🔥 {{ 'home.trending' | translate }}</h2>
      </div>
      <div class="grid">
        <shop-product-card *ngFor="let p of topPicks()" [product]="p" />
      </div>
    </section>
  `,
  styles: [`
    .hero { padding: 16px 0; }
    .hero-grid { display: grid; grid-template-columns: 2fr 1fr; gap: 16px; }
    .banner-stack { display: grid; grid-template-rows: 1fr 1fr; gap: 16px; }
    .banner {
      display: block;
      border-radius: 8px;
      padding: 32px;
      min-height: 200px;
      position: relative;
      cursor: pointer;
      overflow: hidden;
      background: linear-gradient(135deg, var(--tr-primary), #ff9a4d);
      color: white;
    }
    .banner.big { min-height: 340px; }
    .banner.green { background: linear-gradient(135deg, #00a047, #4dc983); }
    .banner.purple { background: linear-gradient(135deg, #8e44ad, #c39bd3); }
    .banner small { font-size: 12px; letter-spacing: 2px; font-weight: 700; opacity: .85; }
    .banner h2, .banner h3 { margin: 8px 0; font-weight: 800; }
    .banner h2 { font-size: 36px; }
    .banner h3 { font-size: 22px; }
    .cta { display: inline-block; margin-top: 12px; padding: 8px 16px; background: rgba(255,255,255,.2); border-radius: 4px; font-weight: 600; }

    .features {
      display: grid;
      grid-template-columns: repeat(4, 1fr);
      gap: 12px;
      padding: 16px;
      margin: 16px auto;
      background: white;
      border-radius: 6px;
    }
    .feat { display: flex; align-items: center; gap: 8px; font-size: 13px; font-weight: 500; }
    .feat span { color: var(--tr-subtext); }

    .cats {
      display: grid;
      grid-template-columns: repeat(8, 1fr);
      gap: 12px;
      margin: 24px auto;
    }
    .cat-tile {
      display: flex;
      flex-direction: column;
      align-items: center;
      justify-content: center;
      padding: 20px 8px;
      border-radius: 8px;
      font-size: 12px;
      font-weight: 600;
      color: var(--tr-text);
      gap: 8px;
      transition: transform .15s, box-shadow .15s;
      &:hover { transform: translateY(-2px); box-shadow: var(--tr-shadow-hover); }
    }
    .cat-tile span { font-size: 24px; }
    .cat-tile { font-size: 20px; }
    .cat-tile span:last-child { font-size: 12px; }

    .row { margin: 32px auto; }
    .row-head { display: flex; justify-content: space-between; align-items: center; margin-bottom: 16px; }
    .row-head h2 { font-size: 20px; font-weight: 700; }
    .countdown { background: var(--tr-red); color: white; padding: 6px 12px; border-radius: 4px; font-weight: 700; }

    .grid {
      display: grid;
      grid-template-columns: repeat(6, 1fr);
      gap: 12px;
    }
    @media (max-width: 1100px) { .grid, .cats { grid-template-columns: repeat(4, 1fr); } .features { grid-template-columns: repeat(2, 1fr); } }
    @media (max-width: 700px)  { .grid, .cats { grid-template-columns: repeat(2, 1fr); } .hero-grid { grid-template-columns: 1fr; } }
  `]
})
export class HomeComponent implements OnInit {
  flashSale = signal<ShopProduct[]>([]);
  topPicks = signal<ShopProduct[]>([]);
  constructor(private catalog: CatalogService) {}
  ngOnInit() {
    this.catalog.flashSale().subscribe(r => this.flashSale.set(r));
    this.catalog.getAll().subscribe(r => this.topPicks.set(r));
  }
}
