import { Injectable, signal } from '@angular/core';

export type ToastKind = 'success' | 'error' | 'info' | 'warning';
export interface Toast { id: number; kind: ToastKind; message: string; }

@Injectable({ providedIn: 'root' })
export class ToastService {
  private nextId = 1;
  readonly toasts = signal<Toast[]>([]);

  show(kind: ToastKind, message: string, durationMs = 3500) {
    const id = this.nextId++;
    this.toasts.update(list => [...list, { id, kind, message }]);
    setTimeout(() => this.dismiss(id), durationMs);
  }
  success(m: string) { this.show('success', m); }
  error(m: string)   { this.show('error', m, 5000); }
  info(m: string)    { this.show('info', m); }
  warning(m: string) { this.show('warning', m); }

  dismiss(id: number) { this.toasts.update(list => list.filter(t => t.id !== id)); }
}
