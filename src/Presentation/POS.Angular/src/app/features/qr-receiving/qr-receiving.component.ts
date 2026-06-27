import { Component, OnInit, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { QrReceivingService } from '../../core/services/qr-receiving.service';

@Component({
  selector: 'app-qr-receiving',
  standalone: true,
  imports: [CommonModule, FormsModule],
  template: `
    <h2 class="page-title">QR Receiving</h2>
    <div style="display:grid;grid-template-columns:1fr 1fr;gap:16px;margin-bottom:16px;">
      <div class="card">
        <h3>Generate QR</h3>
        <div class="form-row"><label>Sender Signature</label><input [(ngModel)]="gen.senderSignature"/></div>
        <div class="form-row"><label>Expiry (minutes)</label><input type="number" [(ngModel)]="gen.expiryMinutes"/></div>
        <button class="primary" (click)="generate()" style="width:100%">Generate</button>
        <div *ngIf="generatedCode" style="margin-top:12px;">
          <small style="color:var(--subtext)">Code</small>
          <div style="background:var(--surface);padding:8px;border-radius:4px;font-family:monospace;color:var(--yellow);">{{ generatedCode }}</div>
        </div>
      </div>
      <div class="card">
        <h3>Scan &amp; Confirm</h3>
        <div class="form-row"><label>QR Code</label><input [(ngModel)]="scn.qrCode"/></div>
        <div class="form-row"><label>Received By</label><input [(ngModel)]="scn.receivedBy"/></div>
        <div class="form-row">
          <label><input type="checkbox" [(ngModel)]="scn.hasDiscrepancy"/> Has Discrepancy</label>
        </div>
        <button class="info" (click)="scan()" style="width:100%">Confirm Scan</button>
        <p *ngIf="status" style="color:var(--green);margin-top:8px;">{{ status }}</p>
      </div>
    </div>
    <div class="card">
      <h3>Active Sessions</h3>
      <table>
        <thead><tr><th>QR Code</th><th>Sender</th><th>Expires</th><th>Used</th></tr></thead>
        <tbody>
          <tr *ngFor="let s of sessions()">
            <td style="font-family:monospace;">{{ s.qrCode }}</td>
            <td>{{ s.senderSignature }}</td>
            <td>{{ s.expiresAt | date:'short' }}</td>
            <td>{{ s.isUsed ? '✔' : '—' }}</td>
          </tr>
        </tbody>
      </table>
    </div>
  `
})
export class QrReceivingComponent implements OnInit {
  gen = { senderSignature: '', expiryMinutes: 60 };
  scn = { qrCode: '', receivedBy: '', hasDiscrepancy: false };
  generatedCode = '';
  status = '';
  sessions = signal<any[]>([]);
  constructor(private svc: QrReceivingService) {}
  ngOnInit() { this.reload(); }
  reload() { this.svc.active().subscribe({ next: r => this.sessions.set(r), error: () => this.sessions.set([]) }); }
  generate() {
    if (!this.gen.senderSignature) { this.status = 'Sender required'; return; }
    this.svc.generate(this.gen).subscribe({
      next: r => { this.generatedCode = r.qrCode; this.status = 'Generated'; this.reload(); },
      error: () => this.status = 'Failed'
    });
  }
  scan() {
    if (!this.scn.qrCode || !this.scn.receivedBy) { this.status = 'Code + receiver required'; return; }
    this.svc.scan(this.scn).subscribe({
      next: () => { this.status = 'Scan confirmed'; this.reload(); },
      error: e => this.status = `Failed: ${e?.error?.message ?? 'unknown'}`
    });
  }
}
