import { Component, computed, inject, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterLink, RouterLinkActive, RouterOutlet } from '@angular/router';
import { TranslateModule } from '@ngx-translate/core';
import { LanguageService } from '../core/services/language.service';
import { AuthService } from '../core/services/auth.service';

interface NavItem { path: string; icon: string; labelKey: string; permission?: string; roles?: string[]; }

@Component({
  selector: 'app-main-layout',
  standalone: true,
  imports: [CommonModule, RouterOutlet, RouterLink, RouterLinkActive, TranslateModule],
  template: `
    <div class="shell" [class.rtl]="lang.isRtl()" [class.collapsed]="collapsed()">
      <aside class="sidebar">
        <div class="brand">
          <span class="logo">⚡</span>
          <span class="name">{{ 'app.title' | translate }}</span>
        </div>

        <nav class="nav">
          @for (item of visibleNav(); track item.path) {
            <a [routerLink]="item.path" routerLinkActive="active" [title]="item.labelKey | translate">
              <span class="ico">{{ item.icon }}</span>
              <span class="lbl">{{ item.labelKey | translate }}</span>
            </a>
          }
        </nav>

        <button class="collapse-btn" (click)="collapsed.set(!collapsed())">
          {{ collapsed() ? '»' : '«' }}
        </button>
      </aside>

      <div class="main">
        <header class="topbar">
          <div class="search-wrap">
            <span class="search-ico">🔍</span>
            <input type="text" [placeholder]="'common.search' | translate" />
          </div>
          <div class="spacer"></div>

          <button class="icon-btn" (click)="lang.toggle()" [title]="lang.currentLang() === 'en' ? 'العربية' : 'English'">
            🌐
          </button>

          <div class="user-menu" (click)="menuOpen.set(!menuOpen())">
            <div class="avatar">{{ initials() }}</div>
            <div class="user-info">
              <span class="user-name">{{ user()?.fullName }}</span>
              <span class="user-role">{{ user()?.roles?.[0] || 'User' }}</span>
            </div>
            <span class="chev">▾</span>

            @if (menuOpen()) {
              <div class="menu" (click)="$event.stopPropagation()">
                <div class="menu-header">
                  <strong>{{ user()?.fullName }}</strong>
                  <small>{{ user()?.email }}</small>
                </div>
                <a class="menu-item" (click)="menuOpen.set(false)">👤 Profile</a>
                <a class="menu-item" (click)="menuOpen.set(false)">⚙️ Settings</a>
                <div class="divider"></div>
                <a class="menu-item danger" (click)="logout()">🚪 Logout</a>
              </div>
            }
          </div>
        </header>

        <main class="content">
          <router-outlet />
        </main>
      </div>
    </div>
  `,
  styles: [`
    .shell { display: flex; height: 100vh; background: var(--base); }
    .shell.rtl { direction: rtl; }

    .sidebar {
      width: 240px;
      background: linear-gradient(180deg, var(--mantle), #14141f);
      padding: 16px 8px;
      display: flex; flex-direction: column;
      border-right: 1px solid rgba(255,255,255,0.04);
      transition: width .2s ease;
      position: relative;
    }
    .shell.collapsed .sidebar { width: 72px; }
    .shell.collapsed .lbl, .shell.collapsed .name, .shell.collapsed .user-info { display: none; }

    .brand {
      display: flex; align-items: center; gap: 10px;
      padding: 8px 12px 18px; color: var(--text); font-weight: 700; font-size: 16px;
    }
    .brand .logo {
      width: 36px; height: 36px; display: grid; place-items: center;
      border-radius: 10px;
      background: linear-gradient(135deg, var(--mauve), var(--blue));
      color: var(--base); font-size: 18px;
      flex-shrink: 0;
    }

    .nav { display: flex; flex-direction: column; gap: 2px; overflow-y: auto; flex: 1; }
    .nav a {
      display: flex; align-items: center; gap: 12px;
      padding: 10px 12px; margin: 0 4px;
      border-radius: 8px;
      color: var(--subtext); text-decoration: none;
      font-size: 14px;
      transition: all .15s;
      white-space: nowrap; overflow: hidden;
    }
    .nav a .ico { font-size: 16px; width: 20px; text-align: center; flex-shrink: 0; }
    .nav a:hover { background: rgba(255,255,255,0.04); color: var(--text); transform: translateX(2px); }
    .nav a.active {
      background: linear-gradient(90deg, rgba(166,227,161,0.15), transparent);
      color: var(--green);
      font-weight: 600;
      box-shadow: inset 3px 0 0 var(--green);
    }
    .shell.rtl .nav a.active { box-shadow: inset -3px 0 0 var(--green); }

    .collapse-btn {
      position: absolute; bottom: 16px; right: -12px;
      width: 24px; height: 24px; border-radius: 50%;
      background: var(--surface1); color: var(--text);
      display: grid; place-items: center; padding: 0;
      box-shadow: 0 2px 8px rgba(0,0,0,0.3); font-size: 12px;
    }
    .collapse-btn:hover { background: var(--blue); color: var(--base); }

    .main { flex: 1; display: flex; flex-direction: column; min-width: 0; }
    .topbar {
      display: flex; align-items: center; gap: 12px;
      padding: 10px 20px;
      background: var(--mantle);
      border-bottom: 1px solid rgba(255,255,255,0.04);
      height: 60px;
    }
    .search-wrap {
      position: relative; flex: 0 1 360px;
    }
    .search-wrap .search-ico { position: absolute; left: 10px; top: 50%; transform: translateY(-50%); color: var(--subtext); font-size: 13px; }
    .search-wrap input {
      padding-left: 32px; background: var(--base); border: 1px solid rgba(255,255,255,0.04);
      width: 100%; height: 36px;
    }
    .spacer { flex: 1; }

    .icon-btn {
      background: transparent; padding: 8px; font-size: 16px;
      color: var(--subtext); border-radius: 8px;
    }
    .icon-btn:hover { background: var(--surface); color: var(--text); }

    .user-menu {
      display: flex; align-items: center; gap: 10px;
      padding: 6px 10px; border-radius: 10px;
      cursor: pointer; position: relative;
      transition: background .15s;
    }
    .user-menu:hover { background: var(--surface); }
    .avatar {
      width: 34px; height: 34px; border-radius: 50%;
      background: linear-gradient(135deg, var(--blue), var(--mauve));
      color: var(--base); display: grid; place-items: center;
      font-weight: 700; font-size: 13px;
    }
    .user-info { display: flex; flex-direction: column; line-height: 1.2; }
    .user-name { font-size: 13px; font-weight: 600; color: var(--text); }
    .user-role { font-size: 11px; color: var(--subtext); }
    .chev { color: var(--subtext); font-size: 10px; }

    .menu {
      position: absolute; top: calc(100% + 6px); right: 0;
      min-width: 220px; background: var(--mantle);
      border: 1px solid rgba(255,255,255,0.06); border-radius: 10px;
      box-shadow: 0 12px 32px rgba(0,0,0,0.4);
      overflow: hidden; z-index: 100;
      animation: dropIn .15s ease-out;
    }
    @keyframes dropIn { from { opacity: 0; transform: translateY(-6px); } to { opacity: 1; transform: translateY(0); } }
    .shell.rtl .menu { right: auto; left: 0; }
    .menu-header { padding: 14px 14px 10px; border-bottom: 1px solid rgba(255,255,255,0.05); display: flex; flex-direction: column; gap: 2px; }
    .menu-header strong { font-size: 14px; }
    .menu-header small { color: var(--subtext); font-size: 12px; }
    .menu-item {
      display: block; padding: 10px 14px;
      color: var(--text); text-decoration: none;
      font-size: 13px; cursor: pointer;
    }
    .menu-item:hover { background: var(--surface); }
    .menu-item.danger { color: var(--red); }
    .divider { height: 1px; background: rgba(255,255,255,0.05); margin: 4px 0; }

    .content { flex: 1; overflow: auto; padding: 24px; }
  `]
})
export class MainLayoutComponent {
  lang = inject(LanguageService);
  private auth = inject(AuthService);

  collapsed = signal(false);
  menuOpen = signal(false);
  user = this.auth.currentUser;

  private nav: NavItem[] = [
    { path: '/dashboard',      icon: '📊', labelKey: 'nav.dashboard' },
    { path: '/sales',          icon: '🛒', labelKey: 'nav.sales' },
    { path: '/products',       icon: '📦', labelKey: 'nav.products' },
    { path: '/purchases',      icon: '📥', labelKey: 'nav.purchases' },
    { path: '/inventory',      icon: '🏬', labelKey: 'nav.inventory' },
    { path: '/invoices',       icon: '🧾', labelKey: 'nav.invoices' },
    { path: '/expenses',       icon: '💸', labelKey: 'nav.expenses' },
    { path: '/payment-orders', icon: '💰', labelKey: 'nav.paymentOrders' },
    { path: '/receipt-orders', icon: '📑', labelKey: 'nav.receiptOrders' },
    { path: '/reports',        icon: '📈', labelKey: 'nav.reports' },
    { path: '/customers',      icon: '👤', labelKey: 'nav.customers' },
    { path: '/suppliers',      icon: '🚚', labelKey: 'nav.suppliers' },
    { path: '/warehouses',     icon: '🏢', labelKey: 'nav.warehouses' },
    { path: '/qr-receiving',   icon: '📱', labelKey: 'nav.qrReceiving' },
    { path: '/users',          icon: '👥', labelKey: 'nav.users',    roles: ['Administrator'] },
    { path: '/roles',          icon: '🔑', labelKey: 'nav.roles',    roles: ['Administrator'] },
    { path: '/audit',          icon: '🛡️', labelKey: 'nav.audit' }
  ];

  visibleNav = computed(() => this.nav.filter(i => !i.roles || this.auth.hasAnyRole(...i.roles)));

  initials = computed(() => {
    const n = this.user()?.fullName ?? this.user()?.username ?? '?';
    return n.split(' ').map(p => p[0]).slice(0, 2).join('').toUpperCase();
  });

  logout() { this.auth.logout(); }
}
