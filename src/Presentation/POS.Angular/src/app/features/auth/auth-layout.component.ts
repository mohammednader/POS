import { Component, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterOutlet } from '@angular/router';
import { TranslateModule } from '@ngx-translate/core';
import { LanguageService } from '../../core/services/language.service';

@Component({
  selector: 'app-auth-layout',
  standalone: true,
  imports: [CommonModule, RouterOutlet, TranslateModule],
  template: `
    <div class="auth-shell" [class.rtl]="lang.isRtl()">
      <div class="bg-blobs">
        <span class="blob b1"></span>
        <span class="blob b2"></span>
        <span class="blob b3"></span>
      </div>

      <aside class="brand-pane">
        <div class="brand-content">
          <div class="logo">⚡</div>
          <h1>{{ 'app.title' | translate }}</h1>
          <p class="tagline">{{ 'auth.tagline' | translate }}</p>
          <ul class="features">
            <li><span>🛒</span> {{ 'auth.feature.sales' | translate }}</li>
            <li><span>📦</span> {{ 'auth.feature.inventory' | translate }}</li>
            <li><span>📊</span> {{ 'auth.feature.dashboards' | translate }}</li>
            <li><span>🛡️</span> {{ 'auth.feature.security' | translate }}</li>
          </ul>
        </div>
        <div class="footer-note">© {{ year }} POS System</div>
      </aside>

      <main class="form-pane">
        <div class="lang-flip">
          <button (click)="lang.toggle()">{{ lang.currentLang() === 'en' ? 'العربية' : 'English' }}</button>
        </div>
        <div class="card-wrap">
          <router-outlet />
        </div>
      </main>
    </div>
  `,
  styles: [`
    :host { display: block; height: 100vh; overflow: hidden; }
    .auth-shell {
      position: relative;
      display: grid;
      grid-template-columns: 1.05fr 1fr;
      height: 100vh;
      background:
        radial-gradient(circle at 20% 10%, #2a2a3e 0%, transparent 40%),
        radial-gradient(circle at 80% 90%, #1f2233 0%, transparent 40%),
        var(--base);
    }
    .auth-shell.rtl { direction: rtl; }
    .bg-blobs { position: absolute; inset: 0; overflow: hidden; pointer-events: none; }
    .blob {
      position: absolute; width: 420px; height: 420px; border-radius: 50%;
      filter: blur(80px); opacity: 0.35;
      animation: float 14s ease-in-out infinite;
    }
    .blob.b1 { background: var(--mauve); top: -120px; left: -120px; }
    .blob.b2 { background: var(--blue);  bottom: -100px; right: 30%; animation-delay: -4s; }
    .blob.b3 { background: var(--green); top: 40%; right: -120px; animation-delay: -8s; }
    @keyframes float {
      0%,100% { transform: translate(0,0) scale(1); }
      50%     { transform: translate(40px, -30px) scale(1.1); }
    }
    .brand-pane {
      position: relative; z-index: 1;
      display: flex; flex-direction: column; justify-content: space-between;
      padding: 56px 48px;
      color: var(--text);
    }
    .logo {
      font-size: 48px;
      width: 80px; height: 80px;
      display: grid; place-items: center;
      border-radius: 20px;
      background: linear-gradient(135deg, var(--mauve), var(--blue));
      color: var(--base);
      box-shadow: 0 10px 30px rgba(137,180,250,0.25);
      animation: pulse 3s ease-in-out infinite;
    }
    @keyframes pulse { 0%,100% { transform: scale(1); } 50% { transform: scale(1.04); } }
    h1 { font-size: 36px; margin: 24px 0 8px; letter-spacing: -0.5px; }
    .tagline { color: var(--subtext); font-size: 16px; max-width: 380px; line-height: 1.5; }
    .features { list-style: none; padding: 0; margin: 32px 0 0; display: grid; gap: 12px; }
    .features li {
      display: flex; align-items: center; gap: 12px;
      padding: 12px 16px;
      background: rgba(255,255,255,0.04);
      border: 1px solid rgba(255,255,255,0.06);
      border-radius: 10px;
      font-size: 14px;
      backdrop-filter: blur(6px);
      transition: transform .2s, background .2s;
    }
    .features li:hover { transform: translateX(4px); background: rgba(255,255,255,0.07); }
    .features li span { font-size: 20px; }
    .footer-note { color: var(--subtext); font-size: 12px; }
    .form-pane {
      position: relative; z-index: 1;
      display: flex; flex-direction: column;
      padding: 24px 40px;
      background: rgba(24,24,37,0.6);
      backdrop-filter: blur(10px);
    }
    .lang-flip { text-align: right; }
    .lang-flip button {
      background: transparent; color: var(--subtext); padding: 6px 12px;
      border: 1px solid var(--surface1); border-radius: 6px; font-size: 12px;
    }
    .lang-flip button:hover { color: var(--text); border-color: var(--blue); }
    .card-wrap { flex: 1; display: grid; place-items: center; }
    @media (max-width: 880px) {
      .auth-shell { grid-template-columns: 1fr; }
      .brand-pane { display: none; }
    }
  `]
})
export class AuthLayoutComponent {
  lang = inject(LanguageService);
  year = new Date().getFullYear();
}
