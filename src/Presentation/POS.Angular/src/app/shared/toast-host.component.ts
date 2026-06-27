import { Component, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ToastService } from '../core/services/toast.service';

@Component({
  selector: 'app-toast-host',
  standalone: true,
  imports: [CommonModule],
  template: `
    <div class="toast-host" role="status" aria-live="polite">
      @for (t of toasts.toasts(); track t.id) {
        <div class="toast" [class]="t.kind" (click)="toasts.dismiss(t.id)">
          <span class="icon">{{ icon(t.kind) }}</span>
          <span class="msg">{{ t.message }}</span>
        </div>
      }
    </div>
  `,
  styles: [`
    .toast-host { position: fixed; top: 16px; right: 16px; z-index: 9999; display: flex; flex-direction: column; gap: 8px; pointer-events: none; }
    .toast {
      pointer-events: auto;
      display: flex; align-items: center; gap: 10px;
      min-width: 260px; max-width: 420px;
      padding: 10px 14px;
      border-radius: 8px;
      background: var(--mantle);
      color: var(--text);
      border-left: 4px solid var(--blue);
      box-shadow: 0 8px 24px rgba(0,0,0,0.35);
      animation: slideIn .25s ease-out;
      cursor: pointer;
      font-size: 14px;
    }
    .toast.success { border-left-color: var(--green); }
    .toast.error   { border-left-color: var(--red); }
    .toast.warning { border-left-color: var(--yellow); }
    .toast.info    { border-left-color: var(--blue); }
    .icon { font-size: 18px; }
    @keyframes slideIn {
      from { transform: translateX(20px); opacity: 0; }
      to   { transform: translateX(0); opacity: 1; }
    }
  `]
})
export class ToastHostComponent {
  toasts = inject(ToastService);
  icon(kind: string): string {
    return kind === 'success' ? '✅' : kind === 'error' ? '⛔' : kind === 'warning' ? '⚠️' : 'ℹ️';
  }
}
