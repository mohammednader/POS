import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';

export interface DailyPoint { date: string; revenue: number; orderCount: number; }
export interface TopProduct { productName: string; qtySold: number; revenue: number; }
export interface RecentOrder { id: string; orderNumber: string; total: number; status: string; createdAt: string; }
export interface DashboardSummary {
  todayRevenue: number;
  todayOrders: number;
  monthRevenue: number;
  monthOrders: number;
  totalCustomers: number;
  totalProducts: number;
  lowStockCount: number;
  revenueLast14Days: DailyPoint[];
  topProducts: TopProduct[];
  recentOrders: RecentOrder[];
}

@Injectable({ providedIn: 'root' })
export class DashboardService {
  private http = inject(HttpClient);
  private base = `${environment.apiUrl}/dashboard`;

  summary(): Observable<DashboardSummary> {
    return this.http.get<DashboardSummary>(`${this.base}/summary`);
  }
}
