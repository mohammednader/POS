import { Injectable } from '@angular/core';
import { ApiService } from './api.service';

@Injectable({ providedIn: 'root' })
export class QrReceivingService {
  constructor(private api: ApiService) {}
  generate(body: { senderSignature: string; linkedGrnId?: string; expiryMinutes?: number }) {
    return this.api.post<{ sessionId: string; qrCode: string; expiresAt: string }>('qr/generate', body);
  }
  scan(body: { qrCode: string; receivedBy: string; hasDiscrepancy?: boolean; discrepancyNotes?: string }) {
    return this.api.post<{ sessionId: string }>('qr/scan', body);
  }
  active() { return this.api.get<any[]>('qr/active'); }
}
