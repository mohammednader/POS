import { Component, OnInit, inject, signal } from '@angular/core';
import { CommonModule, DatePipe } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { RouterLink } from '@angular/router';
import { UsersService, UserListItem } from '../../core/services/users.service';
import { ToastService } from '../../core/services/toast.service';

@Component({
  selector: 'app-users',
  standalone: true,
  imports: [CommonModule, FormsModule, RouterLink, DatePipe],
  template: `
    <div class="page">
      <header class="page-head">
        <div>
          <h1>👥 User Management</h1>
          <p class="subtitle">{{ users().length }} users · {{ activeCount() }} active</p>
        </div>
        <a routerLink="/users/new" class="primary"> + Add User</a>
      </header>

      <div class="toolbar">
        <div class="search-wrap">
          <span>🔍</span>
          <input type="text" [(ngModel)]="search" (input)="reload()" placeholder="Search by name, username, or email…" />
        </div>
        <select [(ngModel)]="roleFilter" (change)="reload()">
          <option value="">All Roles</option>
          <option *ngFor="let r of allRoles()" [value]="r">{{ r }}</option>
        </select>
        <select [(ngModel)]="statusFilter" (change)="reload()">
          <option value="">All Status</option>
          <option value="active">Active</option>
          <option value="inactive">Inactive</option>
        </select>
      </div>

      @if (loading()) {
        <div class="skeleton">
          <div *ngFor="let _ of [1,2,3,4,5]" class="skel-row"></div>
        </div>
      } @else if (filtered().length === 0) {
        <div class="empty">
          <div class="empty-icon">🔎</div>
          <p>No users match your filters.</p>
        </div>
      } @else {
        <div class="grid">
          @for (u of filtered(); track u.id) {
            <div class="user-card" [class.inactive]="!u.isActive">
              <div class="avatar" [style.background]="avatarBg(u.username)">{{ initials(u) }}</div>
              <div class="info">
                <div class="name">{{ u.fullName }} <span class="status-dot" [class.on]="u.isActive"></span></div>
                <div class="meta">{{ '@' + u.username }} · {{ u.email }}</div>
                <div class="roles">
                  @for (r of u.roles; track r) { <span class="badge">{{ r }}</span> }
                  @if (u.roles.length === 0) { <span class="badge muted">No roles</span> }
                </div>
                @if (u.lastLoginAt) {
                  <div class="last-login">Last login: {{ u.lastLoginAt | date:'medium' }}</div>
                } @else {
                  <div class="last-login muted">Never logged in</div>
                }
              </div>
              <div class="actions">
                <a [routerLink]="['/users', u.id]" class="icon" title="Edit">✏️</a>
                <button class="icon" [title]="u.isActive ? 'Deactivate' : 'Activate'" (click)="toggleActive(u)">
                  {{ u.isActive ? '⏸️' : '▶️' }}
                </button>
                <button class="icon" title="Reset password" (click)="resetPwd(u)">🔑</button>
                <button class="icon danger" title="Delete" (click)="remove(u)">🗑️</button>
              </div>
            </div>
          }
        </div>
      }
    </div>
  `,
  styles: [`
    .page { animation: fadeIn .3s ease; }
    @keyframes fadeIn { from { opacity: 0; transform: translateY(4px); } to { opacity: 1; transform: translateY(0); } }
    .page-head { display: flex; justify-content: space-between; align-items: end; margin-bottom: 18px; }
    h1 { margin: 0; font-size: 24px; }
    .subtitle { margin: 4px 0 0; color: var(--subtext); font-size: 13px; }
    .primary { background: linear-gradient(135deg, var(--green), #7cc879); color: var(--base); padding: 10px 18px; border-radius: 8px; text-decoration: none; font-weight: 600; font-size: 14px; transition: transform .15s; }
    .primary:hover { transform: translateY(-1px); }

    .toolbar { display: flex; gap: 10px; margin-bottom: 18px; flex-wrap: wrap; }
    .search-wrap { position: relative; flex: 1; min-width: 260px; }
    .search-wrap span { position: absolute; left: 10px; top: 50%; transform: translateY(-50%); color: var(--subtext); font-size: 13px; }
    .search-wrap input { padding-left: 32px; }
    select { width: auto; min-width: 140px; }

    .grid { display: grid; grid-template-columns: repeat(auto-fill, minmax(360px, 1fr)); gap: 14px; }
    .user-card {
      display: grid; grid-template-columns: auto 1fr auto; gap: 14px;
      padding: 16px; background: var(--mantle); border-radius: 12px;
      border: 1px solid rgba(255,255,255,0.04);
      transition: all .2s;
      animation: cardIn .3s ease backwards;
    }
    .user-card:hover { transform: translateY(-2px); box-shadow: 0 8px 24px rgba(0,0,0,0.25); border-color: rgba(137,180,250,0.2); }
    .user-card.inactive { opacity: 0.55; }
    @keyframes cardIn { from { opacity: 0; transform: translateY(6px); } to { opacity: 1; transform: translateY(0); } }
    .avatar { width: 48px; height: 48px; border-radius: 12px; display: grid; place-items: center; color: var(--base); font-weight: 700; font-size: 16px; }
    .info { min-width: 0; }
    .name { font-weight: 600; display: flex; align-items: center; gap: 8px; }
    .status-dot { width: 8px; height: 8px; border-radius: 50%; background: var(--surface1); }
    .status-dot.on { background: var(--green); box-shadow: 0 0 6px var(--green); }
    .meta { color: var(--subtext); font-size: 12px; margin-top: 2px; overflow: hidden; text-overflow: ellipsis; white-space: nowrap; }
    .roles { display: flex; flex-wrap: wrap; gap: 4px; margin-top: 8px; }
    .badge { background: rgba(137,180,250,0.15); color: var(--blue); padding: 2px 8px; border-radius: 4px; font-size: 11px; font-weight: 600; }
    .badge.muted { background: var(--surface); color: var(--subtext); }
    .last-login { margin-top: 8px; font-size: 11px; color: var(--subtext); }
    .last-login.muted { color: var(--surface1); }
    .actions { display: flex; flex-direction: column; gap: 4px; }
    .icon { background: transparent; padding: 6px 8px; font-size: 14px; border-radius: 6px; }
    .icon:hover { background: var(--surface); }
    .icon.danger:hover { background: rgba(243,139,168,0.15); }

    .skeleton { display: grid; gap: 12px; }
    .skel-row { height: 80px; background: linear-gradient(90deg, var(--mantle), var(--surface), var(--mantle)); background-size: 200% 100%; border-radius: 12px; animation: shimmer 1.4s infinite; }
    @keyframes shimmer { from { background-position: 200% 0; } to { background-position: -200% 0; } }
    .empty { text-align: center; padding: 60px 20px; color: var(--subtext); }
    .empty-icon { font-size: 48px; margin-bottom: 12px; opacity: 0.5; }
  `]
})
export class UsersComponent implements OnInit {
  private api = inject(UsersService);
  private toast = inject(ToastService);

  users = signal<UserListItem[]>([]);
  loading = signal(false);
  search = '';
  roleFilter = '';
  statusFilter = '';

  ngOnInit() { this.reload(); }

  reload() {
    this.loading.set(true);
    this.api.list(this.search || undefined).subscribe({
      next: list => { this.users.set(list); this.loading.set(false); },
      error: () => { this.loading.set(false); this.toast.error('Failed to load users.'); }
    });
  }

  filtered() {
    return this.users().filter(u => {
      if (this.roleFilter && !u.roles.includes(this.roleFilter)) return false;
      if (this.statusFilter === 'active' && !u.isActive) return false;
      if (this.statusFilter === 'inactive' && u.isActive) return false;
      return true;
    });
  }

  activeCount() { return this.users().filter(u => u.isActive).length; }
  allRoles() { return [...new Set(this.users().flatMap(u => u.roles))].sort(); }

  initials(u: UserListItem) { return u.fullName.split(' ').map(p => p[0]).slice(0,2).join('').toUpperCase(); }
  avatarBg(seed: string) {
    const palette = ['#89b4fa,#cba6f7', '#a6e3a1,#94e2d5', '#f9e2af,#fab387', '#f38ba8,#cba6f7', '#74c7ec,#89b4fa'];
    let hash = 0;
    for (const c of seed) hash = (hash * 31 + c.charCodeAt(0)) | 0;
    return `linear-gradient(135deg, ${palette[Math.abs(hash) % palette.length]})`;
  }

  toggleActive(u: UserListItem) {
    this.api.setActive(u.id, !u.isActive).subscribe({
      next: () => { this.toast.success(`User ${!u.isActive ? 'activated' : 'deactivated'}.`); this.reload(); },
      error: () => this.toast.error('Failed to update status.')
    });
  }

  resetPwd(u: UserListItem) {
    const pwd = prompt(`Set a new password for ${u.username}:`);
    if (!pwd) return;
    this.api.resetPassword(u.id, pwd).subscribe({
      next: () => this.toast.success('Password reset. User must change it on next login.'),
      error: () => this.toast.error('Failed to reset password.')
    });
  }

  remove(u: UserListItem) {
    if (!confirm(`Delete user "${u.username}"? This cannot be undone.`)) return;
    this.api.delete(u.id).subscribe({
      next: () => { this.toast.success('User deleted.'); this.reload(); },
      error: (err) => this.toast.error(err?.error?.error || 'Failed to delete user.')
    });
  }
}
