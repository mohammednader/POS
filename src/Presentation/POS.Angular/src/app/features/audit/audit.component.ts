import { Component, OnInit, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { TranslateModule } from '@ngx-translate/core';
import { ApiService } from '../../core/services/api.service';

interface AuditLogDto {
  id: string; entityName: string; entityId: string; action: string;
  oldValues?: string; newValues?: string; changedColumns?: string;
  userId?: string; userName?: string; ipAddress?: string; timestamp: string;
}

interface UserActionLogDto {
  id: string; actionType: string; description: string;
  userName?: string; referenceType?: string; referenceId?: string;
  ipAddress?: string; isSuccessful: boolean; performedAt: string;
}

@Component({
  selector: 'app-audit',
  standalone: true,
  imports: [CommonModule, FormsModule, TranslateModule],
  template: `
    <h2 class="page-title">{{ 'audit.title' | translate }}</h2>

    <div class="toolbar">
      <button [class.primary]="tab() === 'data'" (click)="tab.set('data'); load()">{{ 'audit.dataAudit' | translate }}</button>
      <button [class.primary]="tab() === 'user'" (click)="tab.set('user'); load()">{{ 'audit.userActions' | translate }}</button>
      <span class="spacer"></span>
      <input type="date" [(ngModel)]="from"/>
      <input type="date" [(ngModel)]="to"/>
      <button class="info" (click)="load()">{{ 'common.search' | translate }}</button>
    </div>

    <div class="card" *ngIf="tab() === 'data'">
      <table>
        <thead><tr>
          <th>{{ 'audit.entity' | translate }}</th>
          <th>{{ 'audit.action' | translate }}</th>
          <th>{{ 'audit.changedBy' | translate }}</th>
          <th>{{ 'audit.ipAddress' | translate }}</th>
          <th>{{ 'audit.timestamp' | translate }}</th>
        </tr></thead>
        <tbody>
          <tr *ngFor="let r of dataLogs()">
            <td>{{ r.entityName }} ({{ r.entityId.substring(0, 8) }})</td>
            <td><span [class]="'badge ' + r.action.toLowerCase()">{{ r.action }}</span></td>
            <td>{{ r.userName || '—' }}</td>
            <td>{{ r.ipAddress || '—' }}</td>
            <td>{{ r.timestamp | date:'short' }}</td>
          </tr>
          <tr *ngIf="!dataLogs().length"><td colspan="5" style="text-align:center;color:var(--subtext);padding:24px;">{{ 'common.noData' | translate }}</td></tr>
        </tbody>
      </table>
    </div>

    <div class="card" *ngIf="tab() === 'user'">
      <table>
        <thead><tr>
          <th>{{ 'audit.action' | translate }}</th>
          <th>Description</th>
          <th>{{ 'audit.changedBy' | translate }}</th>
          <th>{{ 'audit.ipAddress' | translate }}</th>
          <th>{{ 'common.status' | translate }}</th>
          <th>{{ 'audit.timestamp' | translate }}</th>
        </tr></thead>
        <tbody>
          <tr *ngFor="let r of userLogs()">
            <td>{{ r.actionType }}</td>
            <td>{{ r.description }}</td>
            <td>{{ r.userName || '—' }}</td>
            <td>{{ r.ipAddress || '—' }}</td>
            <td>{{ r.isSuccessful ? '✔' : '✖' }}</td>
            <td>{{ r.performedAt | date:'short' }}</td>
          </tr>
          <tr *ngIf="!userLogs().length"><td colspan="6" style="text-align:center;color:var(--subtext);padding:24px;">{{ 'common.noData' | translate }}</td></tr>
        </tbody>
      </table>
    </div>
  `,
  styles: [`
    .badge { padding: 2px 8px; border-radius: 4px; font-size: 12px; font-weight: 600; }
    .badge.created { background: var(--green); color: var(--base); }
    .badge.updated { background: var(--blue); color: var(--base); }
    .badge.deleted { background: var(--red); color: var(--base); }
  `]
})
export class AuditComponent implements OnInit {
  tab = signal<'data' | 'user'>('data');
  from = new Date(Date.now() - 7 * 86400_000).toISOString().slice(0, 10);
  to = new Date().toISOString().slice(0, 10);
  dataLogs = signal<AuditLogDto[]>([]);
  userLogs = signal<UserActionLogDto[]>([]);
  constructor(private api: ApiService) {}
  ngOnInit() { this.load(); }
  load() {
    if (this.tab() === 'data') {
      this.api.get<AuditLogDto[]>(`audit/by-date?from=${this.from}&to=${this.to}`)
        .subscribe({ next: r => this.dataLogs.set(r), error: () => this.dataLogs.set([]) });
    } else {
      this.api.get<UserActionLogDto[]>(`audit/user-actions?from=${this.from}&to=${this.to}`)
        .subscribe({ next: r => this.userLogs.set(r), error: () => this.userLogs.set([]) });
    }
  }
}
