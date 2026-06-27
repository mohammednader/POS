import { Component, OnInit, computed, inject, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { RolesService, RoleListItem, RoleDetails, PermissionGroup } from '../../core/services/roles.service';
import { ToastService } from '../../core/services/toast.service';

@Component({
  selector: 'app-roles',
  standalone: true,
  imports: [CommonModule, FormsModule],
  template: `
    <div class="page">
      <header class="page-head">
        <div>
          <h1>🔑 Roles &amp; Permissions</h1>
          <p class="subtitle">{{ roles().length }} roles defined</p>
        </div>
        <button class="primary" (click)="newRole()">+ New Role</button>
      </header>

      <div class="layout">
        <aside class="list-pane">
          @for (r of roles(); track r.id) {
            <button class="role-row" [class.active]="selectedId() === r.id" (click)="select(r.id)">
              <div class="row-top">
                <span class="role-name">{{ r.name }}</span>
                @if (r.isSystemRole) { <span class="badge sys">SYSTEM</span> }
              </div>
              <div class="row-meta">{{ r.permissionCount }} permissions · {{ r.userCount }} users</div>
            </button>
          }
        </aside>

        <section class="detail-pane">
          @if (!selected()) {
            <div class="empty">
              <div class="empty-icon">👈</div>
              <p>Select a role to view its permissions.</p>
            </div>
          } @else {
            <div class="detail-head">
              <input class="role-title" [(ngModel)]="editName" [disabled]="selected()!.isSystemRole" />
              <input class="role-desc" [(ngModel)]="editDescription" placeholder="Description…" [disabled]="selected()!.isSystemRole" />
            </div>

            <div class="actions-bar">
              <button class="ghost" (click)="checkAll(true)">Check all</button>
              <button class="ghost" (click)="checkAll(false)">Uncheck all</button>
              <span class="spacer"></span>
              <span class="count">{{ checkedCount() }} / {{ totalPermissionsCount() }} selected</span>
            </div>

            <div class="perms">
              @for (g of permissionGroups(); track g.group) {
                <div class="perm-group">
                  <div class="group-head">
                    <h3>{{ g.group }}</h3>
                    <button class="mini" (click)="toggleGroup(g)">{{ groupAllChecked(g) ? 'Uncheck' : 'Check' }}</button>
                  </div>
                  <div class="perm-list">
                    @for (p of g.permissions; track p) {
                      <label class="perm" [class.checked]="checkedPerms().has(p)">
                        <input type="checkbox" [checked]="checkedPerms().has(p)" (change)="togglePerm(p)" />
                        <span>{{ p }}</span>
                      </label>
                    }
                  </div>
                </div>
              }
            </div>

            <div class="bottom-bar">
              @if (!selected()!.isSystemRole) {
                <button class="danger" (click)="remove()">🗑️ Delete Role</button>
              }
              <span class="spacer"></span>
              <button class="primary" (click)="save()" [disabled]="saving()">
                @if (saving()) { <span class="spinner"></span> } Save Permissions
              </button>
            </div>
          }
        </section>
      </div>
    </div>
  `,
  styles: [`
    .page { animation: fadeIn .3s ease; }
    @keyframes fadeIn { from { opacity: 0; transform: translateY(4px); } to { opacity: 1; transform: translateY(0); } }
    .page-head { display: flex; justify-content: space-between; align-items: end; margin-bottom: 18px; }
    h1 { margin: 0; font-size: 24px; }
    .subtitle { margin: 4px 0 0; color: var(--subtext); font-size: 13px; }
    .primary { background: linear-gradient(135deg, var(--green), #7cc879); color: var(--base); padding: 10px 18px; border-radius: 8px; font-weight: 600; }

    .layout { display: grid; grid-template-columns: 280px 1fr; gap: 18px; }
    .list-pane { background: var(--mantle); border-radius: 12px; padding: 8px; display: flex; flex-direction: column; gap: 4px; max-height: calc(100vh - 200px); overflow-y: auto; }
    .role-row { text-align: left; background: transparent; padding: 10px 12px; border-radius: 8px; display: flex; flex-direction: column; gap: 2px; }
    .role-row:hover { background: var(--surface); }
    .role-row.active { background: rgba(137,180,250,0.15); box-shadow: inset 3px 0 0 var(--blue); }
    .row-top { display: flex; align-items: center; gap: 8px; }
    .role-name { font-weight: 600; color: var(--text); }
    .badge.sys { background: rgba(249,226,175,0.15); color: var(--yellow); font-size: 9px; padding: 1px 6px; border-radius: 3px; font-weight: 700; }
    .row-meta { font-size: 11px; color: var(--subtext); }

    .detail-pane { background: var(--mantle); border-radius: 12px; padding: 22px; display: flex; flex-direction: column; max-height: calc(100vh - 200px); }
    .empty { flex: 1; display: grid; place-items: center; color: var(--subtext); text-align: center; }
    .empty-icon { font-size: 48px; opacity: 0.5; margin-bottom: 12px; }
    .detail-head { display: flex; flex-direction: column; gap: 8px; margin-bottom: 12px; }
    .role-title { font-size: 22px; font-weight: 700; background: transparent; padding: 4px 0; border: none; border-bottom: 2px solid transparent; }
    .role-title:focus { outline: none; border-bottom-color: var(--blue); }
    .role-desc { font-size: 13px; background: transparent; padding: 4px 0; border: none; border-bottom: 1px dashed var(--surface1); color: var(--subtext); }

    .actions-bar { display: flex; align-items: center; gap: 8px; padding: 10px 0; border-top: 1px solid rgba(255,255,255,0.04); border-bottom: 1px solid rgba(255,255,255,0.04); margin-bottom: 12px; }
    .ghost { background: transparent; border: 1px solid var(--surface1); color: var(--subtext); padding: 5px 12px; font-size: 12px; }
    .ghost:hover { color: var(--text); }
    .spacer { flex: 1; }
    .count { color: var(--subtext); font-size: 12px; }

    .perms { overflow-y: auto; flex: 1; padding-right: 4px; }
    .perm-group { margin-bottom: 18px; }
    .group-head { display: flex; align-items: center; justify-content: space-between; margin-bottom: 8px; }
    .group-head h3 { margin: 0; font-size: 13px; color: var(--blue); text-transform: uppercase; letter-spacing: 1px; }
    .mini { background: transparent; padding: 2px 8px; font-size: 11px; color: var(--subtext); border: 1px solid var(--surface1); }
    .mini:hover { color: var(--text); }
    .perm-list { display: grid; grid-template-columns: repeat(auto-fill, minmax(220px, 1fr)); gap: 6px; }
    .perm { display: flex; align-items: center; gap: 8px; padding: 8px 10px; background: var(--base); border-radius: 6px; cursor: pointer; transition: background .15s; }
    .perm:hover { background: var(--surface); }
    .perm.checked { background: rgba(166,227,161,0.1); }
    .perm input { width: auto; }
    .perm span { font-size: 12px; color: var(--text); }

    .bottom-bar { display: flex; gap: 10px; align-items: center; padding-top: 16px; margin-top: 16px; border-top: 1px solid rgba(255,255,255,0.05); }
    .danger { background: rgba(243,139,168,0.15); color: var(--red); }
    .danger:hover { background: rgba(243,139,168,0.25); }
    .spinner { width: 14px; height: 14px; border-radius: 50%; border: 2px solid rgba(255,255,255,0.4); border-top-color: var(--base); animation: spin .8s linear infinite; display: inline-block; margin-right: 6px; }
    @keyframes spin { to { transform: rotate(360deg); } }
  `]
})
export class RolesComponent implements OnInit {
  private api = inject(RolesService);
  private toast = inject(ToastService);

  roles = signal<RoleListItem[]>([]);
  permissionGroups = signal<PermissionGroup[]>([]);
  selectedId = signal<string | null>(null);
  selected = signal<RoleDetails | null>(null);
  checkedPerms = signal<Set<string>>(new Set());
  saving = signal(false);
  editName = '';
  editDescription = '';

  totalPermissionsCount = computed(() => this.permissionGroups().reduce((s, g) => s + g.permissions.length, 0));
  checkedCount = computed(() => this.checkedPerms().size);

  ngOnInit() {
    this.api.permissions().subscribe(g => this.permissionGroups.set(g));
    this.reload();
  }

  reload() {
    this.api.list().subscribe(list => {
      this.roles.set(list);
      if (this.selectedId() && !list.find(r => r.id === this.selectedId())) {
        this.selectedId.set(null);
        this.selected.set(null);
      }
    });
  }

  select(id: string) {
    this.selectedId.set(id);
    this.api.get(id).subscribe(d => {
      this.selected.set(d);
      this.editName = d.name;
      this.editDescription = d.description ?? '';
      this.checkedPerms.set(new Set(d.permissions));
    });
  }

  togglePerm(p: string) {
    const next = new Set(this.checkedPerms());
    next.has(p) ? next.delete(p) : next.add(p);
    this.checkedPerms.set(next);
  }

  groupAllChecked(g: PermissionGroup) { return g.permissions.every(p => this.checkedPerms().has(p)); }
  toggleGroup(g: PermissionGroup) {
    const next = new Set(this.checkedPerms());
    const allOn = this.groupAllChecked(g);
    g.permissions.forEach(p => allOn ? next.delete(p) : next.add(p));
    this.checkedPerms.set(next);
  }

  checkAll(on: boolean) {
    if (!on) { this.checkedPerms.set(new Set()); return; }
    const all = this.permissionGroups().flatMap(g => g.permissions);
    this.checkedPerms.set(new Set(all));
  }

  save() {
    const r = this.selected();
    if (!r) return;
    this.saving.set(true);
    this.api.update({
      id: r.id, name: this.editName, description: this.editDescription || null,
      permissions: [...this.checkedPerms()]
    }).subscribe({
      next: () => { this.saving.set(false); this.toast.success('Role saved.'); this.reload(); this.select(r.id); },
      error: (err) => { this.saving.set(false); this.toast.error(err?.error?.error || 'Save failed.'); }
    });
  }

  remove() {
    const r = this.selected();
    if (!r || !confirm(`Delete role "${r.name}"?`)) return;
    this.api.delete(r.id).subscribe({
      next: () => { this.toast.success('Role deleted.'); this.selectedId.set(null); this.selected.set(null); this.reload(); },
      error: (err) => this.toast.error(err?.error?.error || 'Delete failed.')
    });
  }

  newRole() {
    const name = prompt('New role name:');
    if (!name) return;
    this.api.create({ name, description: null, permissions: [] }).subscribe({
      next: (r) => { this.toast.success('Role created.'); this.reload(); setTimeout(() => this.select(r.id), 200); },
      error: (err) => this.toast.error(err?.error?.error || 'Create failed.')
    });
  }
}
