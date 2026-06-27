import { Component, OnInit, inject, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { ActivatedRoute, Router, RouterLink } from '@angular/router';
import { UsersService, UserDetails } from '../../core/services/users.service';
import { RolesService, RoleListItem } from '../../core/services/roles.service';
import { ToastService } from '../../core/services/toast.service';

@Component({
  selector: 'app-user-edit',
  standalone: true,
  imports: [CommonModule, FormsModule, RouterLink],
  template: `
    <div class="page">
      <div class="breadcrumb">
        <a routerLink="/users">👥 Users</a>
        <span>›</span>
        <span>{{ isNew() ? 'Create New' : (user()?.fullName || 'Edit') }}</span>
      </div>

      <div class="card form-card">
        <h1>{{ isNew() ? '➕ New User' : '✏️ Edit User' }}</h1>

        <div class="grid">
          <label class="field">
            <span>Username</span>
            <input type="text" [(ngModel)]="username" [disabled]="!isNew()" required />
          </label>
          <label class="field">
            <span>Full Name</span>
            <input type="text" [(ngModel)]="fullName" required />
          </label>
          <label class="field">
            <span>Email</span>
            <input type="email" [(ngModel)]="email" required />
          </label>
          <label class="field">
            <span>Phone</span>
            <input type="tel" [(ngModel)]="phone" />
          </label>
          @if (isNew()) {
            <label class="field full">
              <span>Initial Password</span>
              <input type="text" [(ngModel)]="password" required minlength="6" />
            </label>
            <label class="check full">
              <input type="checkbox" [(ngModel)]="mustChangePassword" />
              <span>Require user to change password at first login</span>
            </label>
          }
        </div>

        <h3>Roles</h3>
        <div class="roles-grid">
          @for (r of roles(); track r.id) {
            <label class="role-chip" [class.checked]="selectedRoles().has(r.name)">
              <input type="checkbox" [checked]="selectedRoles().has(r.name)" (change)="toggleRole(r.name)" />
              <span class="role-name">{{ r.name }}</span>
              <span class="perm-count">{{ r.permissionCount }} perms</span>
            </label>
          }
        </div>

        <div class="actions">
          <button class="ghost" (click)="cancel()">Cancel</button>
          <button class="primary" (click)="save()" [disabled]="saving()">
            @if (saving()) { <span class="spinner"></span> } {{ isNew() ? 'Create User' : 'Save Changes' }}
          </button>
        </div>
      </div>
    </div>
  `,
  styles: [`
    .page { max-width: 720px; margin: 0 auto; animation: fadeIn .3s ease; }
    @keyframes fadeIn { from { opacity: 0; transform: translateY(4px); } to { opacity: 1; transform: translateY(0); } }
    .breadcrumb { display: flex; gap: 8px; align-items: center; color: var(--subtext); font-size: 13px; margin-bottom: 16px; }
    .breadcrumb a { color: var(--blue); text-decoration: none; }
    .breadcrumb a:hover { text-decoration: underline; }

    .form-card { padding: 28px; }
    h1 { margin: 0 0 22px; font-size: 22px; }
    h3 { margin: 24px 0 12px; font-size: 14px; color: var(--subtext); text-transform: uppercase; letter-spacing: 1px; }

    .grid { display: grid; grid-template-columns: 1fr 1fr; gap: 12px 14px; }
    .field { display: block; }
    .field.full { grid-column: 1 / -1; }
    .field > span { display: block; font-size: 12px; color: var(--subtext); margin-bottom: 4px; }
    .check { grid-column: 1 / -1; display: flex; gap: 8px; align-items: center; color: var(--subtext); font-size: 13px; cursor: pointer; }
    .check input { width: auto; }

    .roles-grid { display: grid; grid-template-columns: repeat(auto-fill, minmax(200px, 1fr)); gap: 8px; }
    .role-chip {
      display: flex; align-items: center; gap: 8px; padding: 10px 12px;
      background: var(--base); border-radius: 8px;
      border: 1px solid rgba(255,255,255,0.06);
      cursor: pointer;
      transition: all .15s;
    }
    .role-chip:hover { border-color: var(--blue); }
    .role-chip.checked { background: rgba(137,180,250,0.1); border-color: var(--blue); }
    .role-chip input { width: auto; }
    .role-name { flex: 1; font-weight: 600; font-size: 13px; }
    .perm-count { font-size: 11px; color: var(--subtext); }

    .actions { display: flex; justify-content: flex-end; gap: 10px; margin-top: 24px; padding-top: 18px; border-top: 1px solid rgba(255,255,255,0.05); }
    .ghost { background: transparent; border: 1px solid var(--surface1); color: var(--text); }
    .ghost:hover { background: var(--surface); }
    .primary { background: linear-gradient(135deg, var(--green), #7cc879); color: var(--base); display: flex; align-items: center; gap: 8px; }
    .primary:disabled { opacity: .6; cursor: not-allowed; }
    .spinner { width: 14px; height: 14px; border-radius: 50%; border: 2px solid rgba(255,255,255,0.4); border-top-color: var(--base); animation: spin .8s linear infinite; }
    @keyframes spin { to { transform: rotate(360deg); } }
  `]
})
export class UserEditComponent implements OnInit {
  private api = inject(UsersService);
  private rolesApi = inject(RolesService);
  private toast = inject(ToastService);
  private route = inject(ActivatedRoute);
  private router = inject(Router);

  id = signal<string | null>(null);
  user = signal<UserDetails | null>(null);
  roles = signal<RoleListItem[]>([]);
  selectedRoles = signal<Set<string>>(new Set());
  saving = signal(false);

  username = ''; fullName = ''; email = ''; phone = ''; password = ''; mustChangePassword = false;

  isNew(): boolean { return !this.id(); }

  ngOnInit() {
    this.rolesApi.list().subscribe(r => this.roles.set(r));
    const param = this.route.snapshot.paramMap.get('id');
    if (param && param !== 'new') {
      this.id.set(param);
      this.api.get(param).subscribe(u => {
        this.user.set(u);
        this.username = u.username;
        this.fullName = u.fullName;
        this.email = u.email;
        this.phone = u.phoneNumber ?? '';
        this.selectedRoles.set(new Set(u.roles));
      });
    }
  }

  toggleRole(name: string) {
    const next = new Set(this.selectedRoles());
    next.has(name) ? next.delete(name) : next.add(name);
    this.selectedRoles.set(next);
  }

  save() {
    this.saving.set(true);
    const rolesArr = [...this.selectedRoles()];
    if (this.isNew()) {
      this.api.create({
        username: this.username, email: this.email, fullName: this.fullName,
        password: this.password, phoneNumber: this.phone || null,
        defaultWarehouseId: null, mustChangePassword: this.mustChangePassword, roles: rolesArr
      }).subscribe({
        next: () => { this.toast.success('User created.'); this.router.navigate(['/users']); },
        error: (err) => { this.saving.set(false); this.toast.error(err?.error?.error || 'Failed to create user.'); }
      });
    } else {
      this.api.update({
        id: this.id()!, email: this.email, fullName: this.fullName,
        phoneNumber: this.phone || null, defaultWarehouseId: null, roles: rolesArr
      }).subscribe({
        next: () => { this.toast.success('User updated.'); this.router.navigate(['/users']); },
        error: (err) => { this.saving.set(false); this.toast.error(err?.error?.error || 'Failed to update user.'); }
      });
    }
  }

  cancel() { this.router.navigate(['/users']); }
}
