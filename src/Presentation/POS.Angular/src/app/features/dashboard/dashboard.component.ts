import { Component, OnInit, computed, inject, signal } from '@angular/core';
import { CommonModule, DatePipe, DecimalPipe } from '@angular/common';
import { RouterLink } from '@angular/router';
import { DashboardService, DashboardSummary } from '../../core/services/dashboard.service';
import { AuthService } from '../../core/services/auth.service';
import { ToastService } from '../../core/services/toast.service';

@Component({
  selector: 'app-dashboard',
  standalone: true,
  imports: [CommonModule, RouterLink, DatePipe, DecimalPipe],
  template: `
    <div class="page">
      <header class="welcome">
        <div>
          <h1>{{ greeting() }}, {{ firstName() }} 👋</h1>
          <p class="subtitle">Here's what's happening with your business today.</p>
        </div>
        <button class="refresh" (click)="load()">↻ Refresh</button>
      </header>

      @if (loading()) {
        <div class="kpi-grid">
          @for (_ of skeletonRows; track $index) { <div class="kpi-card skeleton-card"></div> }
        </div>
      } @else {
        @if (data(); as d) {
        <div class="kpi-grid">
          <div class="kpi-card primary">
            <div class="kpi-head">
              <span class="kpi-icon">💰</span>
              <span class="kpi-label">Today's Revenue</span>
            </div>
            <div class="kpi-value">{{ d.todayRevenue | number:'1.2-2' }} <small>SAR</small></div>
            <div class="kpi-foot">{{ d.todayOrders }} orders today</div>
          </div>

          <div class="kpi-card info">
            <div class="kpi-head">
              <span class="kpi-icon">📊</span>
              <span class="kpi-label">This Month</span>
            </div>
            <div class="kpi-value">{{ d.monthRevenue | number:'1.2-2' }} <small>SAR</small></div>
            <div class="kpi-foot">{{ d.monthOrders }} orders this month</div>
          </div>

          <div class="kpi-card success">
            <div class="kpi-head">
              <span class="kpi-icon">👥</span>
              <span class="kpi-label">Customers</span>
            </div>
            <div class="kpi-value">{{ d.totalCustomers }}</div>
            <div class="kpi-foot">Total registered</div>
          </div>

          <div class="kpi-card warning">
            <div class="kpi-head">
              <span class="kpi-icon">📦</span>
              <span class="kpi-label">Products</span>
            </div>
            <div class="kpi-value">{{ d.totalProducts }}</div>
            <div class="kpi-foot">
              <span [class.alert]="d.lowStockCount > 0">⚠️ {{ d.lowStockCount }} low stock</span>
            </div>
          </div>
        </div>

        <div class="row">
          <section class="chart-card">
            <div class="card-head">
              <h2>📈 Revenue · Last 14 Days</h2>
              <span class="total-pill">{{ totalRevenue14() | number:'1.2-2' }} SAR</span>
            </div>
            <div class="chart">
              @for (p of d.revenueLast14Days; track p.date) {
                <div class="bar-col" [title]="(p.date | date:'mediumDate') + ' — ' + (p.revenue | number:'1.0-0') + ' SAR'">
                  <div class="bar-fill" [style.height.%]="barHeight(p.revenue)"></div>
                  <span class="bar-day">{{ p.date | date:'EEE' }}</span>
                </div>
              }
            </div>
          </section>

          <section class="top-card">
            <div class="card-head"><h2>🏆 Top Products</h2></div>
            @if (d.topProducts.length === 0) {
              <div class="empty">No sales data yet.</div>
            } @else {
              @for (p of d.topProducts; track p.productName; let i = $index) {
                <div class="top-row">
                  <span class="rank">#{{ i + 1 }}</span>
                  <div class="top-info">
                    <div class="top-name">{{ p.productName }}</div>
                    <div class="top-meta">{{ p.qtySold | number:'1.0-2' }} sold</div>
                  </div>
                  <span class="top-revenue">{{ p.revenue | number:'1.0-0' }}</span>
                </div>
              }
            }
          </section>
        </div>

        <section class="recent-card">
          <div class="card-head">
            <h2>🧾 Recent Orders</h2>
            <a routerLink="/sales" class="more">View all →</a>
          </div>
          @if (d.recentOrders.length === 0) {
            <div class="empty">No recent orders.</div>
          } @else {
            <table>
              <thead><tr><th>Order #</th><th>Status</th><th>Created</th><th class="num">Total</th></tr></thead>
              <tbody>
                @for (o of d.recentOrders; track o.id) {
                  <tr>
                    <td><strong>{{ o.orderNumber }}</strong></td>
                    <td><span class="status" [class]="o.status.toLowerCase()">{{ o.status }}</span></td>
                    <td>{{ o.createdAt | date:'short' }}</td>
                    <td class="num">{{ o.total | number:'1.2-2' }}</td>
                  </tr>
                }
              </tbody>
            </table>
          }
        </section>
        } @else {
          <div class="empty">Failed to load dashboard data.</div>
        }
      }
    </div>
  `,
  styles: [`
    .page { animation: fadeIn .3s ease; max-width: 1400px; margin: 0 auto; }
    @keyframes fadeIn { from { opacity: 0; transform: translateY(4px); } to { opacity: 1; transform: translateY(0); } }
    .welcome { display: flex; justify-content: space-between; align-items: end; margin-bottom: 24px; }
    h1 { margin: 0; font-size: 26px; }
    .subtitle { margin: 6px 0 0; color: var(--subtext); font-size: 14px; }
    .refresh { background: var(--surface); color: var(--text); padding: 8px 14px; font-size: 13px; }

    .kpi-grid { display: grid; grid-template-columns: repeat(auto-fit, minmax(220px, 1fr)); gap: 14px; margin-bottom: 20px; }
    .kpi-card {
      background: var(--mantle);
      border-radius: 14px;
      padding: 20px;
      border: 1px solid rgba(255,255,255,0.04);
      position: relative;
      overflow: hidden;
      transition: transform .2s, box-shadow .2s;
    }
    .kpi-card::after {
      content: ''; position: absolute; top: 0; right: 0; width: 100px; height: 100px;
      border-radius: 50%; opacity: 0.06;
      transform: translate(30%, -30%);
    }
    .kpi-card.primary::after { background: var(--green); }
    .kpi-card.info::after { background: var(--blue); }
    .kpi-card.success::after { background: var(--mauve); }
    .kpi-card.warning::after { background: var(--yellow); }
    .kpi-card:hover { transform: translateY(-3px); box-shadow: 0 12px 32px rgba(0,0,0,0.3); }
    .kpi-head { display: flex; align-items: center; gap: 8px; color: var(--subtext); font-size: 12px; text-transform: uppercase; letter-spacing: 1px; margin-bottom: 12px; }
    .kpi-icon { font-size: 18px; }
    .kpi-value { font-size: 28px; font-weight: 700; color: var(--text); line-height: 1; }
    .kpi-value small { font-size: 14px; color: var(--subtext); font-weight: 400; }
    .kpi-foot { margin-top: 12px; font-size: 12px; color: var(--subtext); }
    .kpi-foot .alert { color: var(--yellow); font-weight: 600; }
    .skeleton-card { height: 140px; background: linear-gradient(90deg, var(--mantle), var(--surface), var(--mantle)); background-size: 200% 100%; animation: shimmer 1.4s infinite; }
    @keyframes shimmer { from { background-position: 200% 0; } to { background-position: -200% 0; } }

    .row { display: grid; grid-template-columns: 1.6fr 1fr; gap: 16px; margin-bottom: 16px; }
    @media (max-width: 1000px) { .row { grid-template-columns: 1fr; } }

    .card-head { display: flex; justify-content: space-between; align-items: center; padding: 16px 20px; border-bottom: 1px solid rgba(255,255,255,0.04); }
    .card-head h2 { margin: 0; font-size: 15px; }
    .total-pill { background: rgba(166,227,161,0.12); color: var(--green); padding: 4px 10px; border-radius: 20px; font-size: 12px; font-weight: 700; }
    .more { color: var(--blue); text-decoration: none; font-size: 12px; }
    .more:hover { text-decoration: underline; }

    .chart-card, .top-card, .recent-card { background: var(--mantle); border-radius: 14px; border: 1px solid rgba(255,255,255,0.04); overflow: hidden; }
    .chart { display: flex; align-items: flex-end; gap: 6px; padding: 18px 20px 12px; height: 220px; }
    .bar-col { flex: 1; display: flex; flex-direction: column; align-items: center; gap: 6px; height: 100%; justify-content: flex-end; cursor: pointer; }
    .bar-fill {
      width: 100%;
      background: linear-gradient(180deg, var(--blue), var(--mauve));
      border-radius: 4px 4px 0 0; min-height: 2px;
      transition: opacity .15s, transform .15s;
    }
    .bar-col:hover .bar-fill { opacity: 0.85; transform: scaleY(1.04); transform-origin: bottom; }
    .bar-day { font-size: 10px; color: var(--subtext); }

    .top-row { display: grid; grid-template-columns: auto 1fr auto; gap: 10px; padding: 10px 16px; align-items: center; border-bottom: 1px solid rgba(255,255,255,0.03); }
    .top-row:last-child { border-bottom: none; }
    .rank { background: var(--surface); color: var(--blue); padding: 2px 8px; border-radius: 4px; font-weight: 700; font-size: 11px; }
    .top-name { font-weight: 600; font-size: 13px; }
    .top-meta { font-size: 11px; color: var(--subtext); }
    .top-revenue { font-weight: 700; color: var(--green); }

    .recent-card table { background: transparent; }
    .recent-card th { background: rgba(255,255,255,0.02); font-size: 11px; text-transform: uppercase; letter-spacing: 1px; color: var(--subtext); }
    .recent-card td { font-size: 13px; border-top: 1px solid rgba(255,255,255,0.03); }
    .recent-card .num { text-align: right; font-variant-numeric: tabular-nums; font-weight: 600; }

    .status { padding: 2px 8px; border-radius: 4px; font-size: 11px; font-weight: 600; }
    .status.open { background: rgba(137,180,250,0.15); color: var(--blue); }
    .status.closed, .status.invoiced { background: rgba(166,227,161,0.15); color: var(--green); }
    .status.cancelled, .status.voided { background: rgba(243,139,168,0.15); color: var(--red); }
    .status.onhold { background: rgba(249,226,175,0.15); color: var(--yellow); }

    .empty { padding: 40px 20px; text-align: center; color: var(--subtext); font-size: 13px; }
  `]
})
export class DashboardComponent implements OnInit {
  private api = inject(DashboardService);
  private auth = inject(AuthService);
  private toast = inject(ToastService);

  data = signal<DashboardSummary | null>(null);
  loading = signal(true);
  skeletonRows = [1, 2, 3, 4];

  firstName = computed(() => (this.auth.currentUser()?.fullName ?? 'there').split(' ')[0]);
  greeting() {
    const h = new Date().getHours();
    return h < 12 ? 'Good morning' : h < 17 ? 'Good afternoon' : 'Good evening';
  }
  totalRevenue14 = computed(() => this.data()?.revenueLast14Days.reduce((s, p) => s + p.revenue, 0) ?? 0);

  ngOnInit() { this.load(); }

  load() {
    this.loading.set(true);
    this.api.summary().subscribe({
      next: d => { this.data.set(d); this.loading.set(false); },
      error: () => { this.loading.set(false); this.toast.error('Failed to load dashboard.'); }
    });
  }

  barHeight(revenue: number): number {
    const max = Math.max(...(this.data()?.revenueLast14Days.map(p => p.revenue) ?? [1]), 1);
    return Math.max((revenue / max) * 100, 2);
  }
}
