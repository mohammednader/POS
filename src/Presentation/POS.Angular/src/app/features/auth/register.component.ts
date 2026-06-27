import { Component, inject, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { Router, RouterLink } from '@angular/router';
import { TranslateModule } from '@ngx-translate/core';
import { AuthService } from '../../core/services/auth.service';
import { ToastService } from '../../core/services/toast.service';

@Component({
  selector: 'app-register',
  standalone: true,
  imports: [CommonModule, FormsModule, RouterLink, TranslateModule],
  template: `
    <form class="auth-card" (submit)="$event.preventDefault(); submit()">
      <h2>{{ 'auth.register.title' | translate }}</h2>
      <p class="subtitle">{{ 'auth.register.subtitle' | translate }}</p>

      <div class="grid">
        <label class="field">
          <span>{{ 'auth.fullName' | translate }}</span>
          <input type="text" name="fullName" [(ngModel)]="fullName" required />
        </label>
        <label class="field">
          <span>{{ 'auth.phone' | translate }}</span>
          <input type="tel" name="phone" [(ngModel)]="phone" />
        </label>
        <label class="field">
          <span>{{ 'auth.username' | translate }}</span>
          <input type="text" name="username" [(ngModel)]="username" autocomplete="username" required />
        </label>
        <label class="field">
          <span>{{ 'auth.email' | translate }}</span>
          <input type="email" name="email" [(ngModel)]="email" autocomplete="email" required />
        </label>
        <label class="field full">
          <span>{{ 'auth.password' | translate }}</span>
          <input type="password" name="pwd" [(ngModel)]="password" autocomplete="new-password" required minlength="6" />
          <div class="strength" [class]="strength()"></div>
        </label>
      </div>

      @if (error()) { <div class="error">{{ error() }}</div> }

      <button class="primary submit-btn" [disabled]="loading()">
        @if (loading()) { <span class="spinner"></span> } {{ 'auth.register.button' | translate }}
      </button>

      <div class="alt">
        {{ 'auth.haveAccount' | translate }}
        <a routerLink="/auth/login">{{ 'auth.login.title' | translate }}</a>
      </div>
    </form>
  `,
  styles: [`
    .auth-card {
      width: 100%; max-width: 480px;
      background: var(--mantle);
      border: 1px solid rgba(255,255,255,0.06);
      border-radius: 16px;
      padding: 28px 32px;
      box-shadow: 0 20px 60px rgba(0,0,0,0.45);
      animation: rise .35s ease-out;
    }
    @keyframes rise { from { opacity: 0; transform: translateY(12px); } to { opacity: 1; transform: translateY(0); } }
    h2 { margin: 0 0 4px; font-size: 24px; }
    .subtitle { margin: 0 0 18px; color: var(--subtext); font-size: 13px; }
    .grid { display: grid; grid-template-columns: 1fr 1fr; gap: 10px 12px; }
    .field { display: block; }
    .field.full { grid-column: 1 / -1; }
    .field > span { display: block; font-size: 12px; color: var(--subtext); margin-bottom: 4px; }
    .strength { height: 4px; margin-top: 6px; border-radius: 3px; background: var(--surface); position: relative; overflow: hidden; }
    .strength::after { content: ''; position: absolute; inset: 0; transition: width .25s, background .25s; width: 0; }
    .strength.weak::after   { width: 33%; background: var(--red); }
    .strength.medium::after { width: 66%; background: var(--yellow); }
    .strength.strong::after { width: 100%; background: var(--green); }
    .submit-btn { width: 100%; margin-top: 14px; display: flex; align-items: center; justify-content: center; gap: 8px; padding: 12px; }
    .submit-btn:disabled { opacity: .6; cursor: not-allowed; }
    .alt { margin-top: 16px; text-align: center; font-size: 13px; color: var(--subtext); }
    .alt a { color: var(--blue); text-decoration: none; font-weight: 600; margin-left: 4px; }
    .alt a:hover { text-decoration: underline; }
    .error {
      background: rgba(243,139,168,0.12); color: var(--red);
      border: 1px solid rgba(243,139,168,0.25);
      border-radius: 8px; padding: 10px 12px; font-size: 13px; margin: 10px 0 0;
    }
    .spinner {
      width: 14px; height: 14px; border-radius: 50%;
      border: 2px solid rgba(255,255,255,0.4); border-top-color: var(--base);
      animation: spin .8s linear infinite;
    }
    @keyframes spin { to { transform: rotate(360deg); } }
  `]
})
export class RegisterComponent {
  private auth = inject(AuthService);
  private router = inject(Router);
  private toast = inject(ToastService);

  fullName = '';
  username = '';
  email = '';
  phone = '';
  password = '';
  loading = signal(false);
  error = signal('');

  strength(): string {
    const p = this.password;
    if (!p) return '';
    let score = 0;
    if (p.length >= 8) score++;
    if (/[A-Z]/.test(p) && /[a-z]/.test(p)) score++;
    if (/\d/.test(p) && /[^A-Za-z0-9]/.test(p)) score++;
    return score === 0 ? 'weak' : score === 1 ? 'weak' : score === 2 ? 'medium' : 'strong';
  }

  submit() {
    if (!this.username || !this.email || !this.fullName || !this.password) return;
    this.loading.set(true);
    this.error.set('');
    this.auth.register({
      username: this.username,
      email: this.email,
      fullName: this.fullName,
      password: this.password,
      phoneNumber: this.phone || null,
      roles: ['Cashier']
    }).subscribe({
      next: () => {
        this.toast.success('Account created. Please log in.');
        this.router.navigate(['/auth/login']);
      },
      error: (err) => {
        this.loading.set(false);
        this.error.set(err?.error?.error || 'Registration failed.');
      }
    });
  }
}
