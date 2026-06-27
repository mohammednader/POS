import { Component, inject, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { Router, RouterLink } from '@angular/router';
import { TranslateModule } from '@ngx-translate/core';
import { AuthService } from '../../core/services/auth.service';
import { ToastService } from '../../core/services/toast.service';

@Component({
  selector: 'app-login',
  standalone: true,
  imports: [CommonModule, FormsModule, RouterLink, TranslateModule],
  template: `
    <form class="auth-card" (submit)="$event.preventDefault(); submit()">
      <h2>{{ 'auth.login.title' | translate }}</h2>
      <p class="subtitle">{{ 'auth.login.subtitle' | translate }}</p>

      <label class="field">
        <span>{{ 'auth.usernameOrEmail' | translate }}</span>
        <input type="text" name="user" [(ngModel)]="usernameOrEmail" autocomplete="username" required />
      </label>

      <label class="field">
        <span>{{ 'auth.password' | translate }}</span>
        <div class="pwd-wrap">
          <input [type]="showPwd() ? 'text' : 'password'" name="pwd" [(ngModel)]="password" autocomplete="current-password" required />
          <button type="button" class="pwd-toggle" (click)="showPwd.set(!showPwd())">{{ showPwd() ? '🙈' : '👁️' }}</button>
        </div>
      </label>

      @if (error()) { <div class="error">{{ error() }}</div> }

      <button class="primary submit-btn" [disabled]="loading()">
        @if (loading()) { <span class="spinner"></span> } {{ 'auth.login.button' | translate }}
      </button>

      <div class="alt">
        {{ 'auth.noAccount' | translate }}
        <a routerLink="/auth/register">{{ 'auth.register.title' | translate }}</a>
      </div>

      <div class="demo">
        <div class="demo-title">{{ 'auth.demoCreds' | translate }}</div>
        <div class="demo-row"><code>admin</code> / <code>Admin&#64;123</code></div>
        <div class="demo-row"><code>cashier</code> / <code>Welcome&#64;123</code></div>
      </div>
    </form>
  `,
  styles: [`
    .auth-card {
      width: 100%; max-width: 420px;
      background: var(--mantle);
      border: 1px solid rgba(255,255,255,0.06);
      border-radius: 16px;
      padding: 32px;
      box-shadow: 0 20px 60px rgba(0,0,0,0.45);
      animation: rise .35s ease-out;
    }
    @keyframes rise { from { opacity: 0; transform: translateY(12px); } to { opacity: 1; transform: translateY(0); } }
    h2 { margin: 0 0 6px; font-size: 26px; }
    .subtitle { margin: 0 0 22px; color: var(--subtext); font-size: 14px; }
    .field { display: block; margin-bottom: 14px; }
    .field > span { display: block; font-size: 12px; color: var(--subtext); margin-bottom: 6px; }
    .pwd-wrap { position: relative; }
    .pwd-toggle {
      position: absolute; inset: 0 6px 0 auto; background: transparent; padding: 0 8px;
      color: var(--subtext); font-size: 16px;
    }
    .pwd-toggle:hover { color: var(--text); background: transparent; }
    .submit-btn { width: 100%; margin-top: 6px; display: flex; align-items: center; justify-content: center; gap: 8px; font-size: 15px; padding: 12px; }
    .submit-btn:disabled { opacity: .6; cursor: not-allowed; }
    .alt { margin-top: 16px; text-align: center; font-size: 13px; color: var(--subtext); }
    .alt a { color: var(--blue); text-decoration: none; font-weight: 600; margin-left: 4px; }
    .alt a:hover { text-decoration: underline; }
    .error {
      background: rgba(243,139,168,0.12); color: var(--red);
      border: 1px solid rgba(243,139,168,0.25);
      border-radius: 8px; padding: 10px 12px; font-size: 13px; margin-bottom: 12px;
    }
    .spinner {
      width: 14px; height: 14px; border-radius: 50%;
      border: 2px solid rgba(255,255,255,0.4); border-top-color: var(--base);
      animation: spin .8s linear infinite;
    }
    @keyframes spin { to { transform: rotate(360deg); } }
    .demo {
      margin-top: 22px; padding: 12px;
      background: rgba(137,180,250,0.08); border-radius: 8px;
      font-size: 12px; color: var(--subtext);
    }
    .demo-title { font-weight: 600; color: var(--text); margin-bottom: 4px; }
    .demo-row { display: flex; gap: 6px; }
    code { background: rgba(255,255,255,0.08); padding: 0 6px; border-radius: 3px; color: var(--green); }
  `]
})
export class LoginComponent {
  private auth = inject(AuthService);
  private router = inject(Router);
  private toast = inject(ToastService);

  usernameOrEmail = '';
  password = '';
  loading = signal(false);
  error = signal('');
  showPwd = signal(false);

  submit() {
    if (!this.usernameOrEmail || !this.password) return;
    this.loading.set(true);
    this.error.set('');
    this.auth.login({ usernameOrEmail: this.usernameOrEmail, password: this.password }).subscribe({
      next: () => {
        this.loading.set(false);
        const name = this.auth.currentUser()?.fullName || 'user';
        this.toast.success(`Welcome back, ${name}!`);
        this.router.navigateByUrl('/dashboard', { replaceUrl: true }).then(ok => {
          if (!ok) {
            console.warn('[Login] navigation to /dashboard returned false; forcing reload.');
            window.location.assign('/dashboard');
          }
        });
      },
      error: (err) => {
        this.loading.set(false);
        this.error.set(err?.error?.error || err?.message || 'Login failed. Please try again.');
      }
    });
  }
}
