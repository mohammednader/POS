import { HttpClient } from '@angular/common/http';
import { Injectable, computed, inject, signal } from '@angular/core';
import { Router } from '@angular/router';
import { Observable, tap } from 'rxjs';
import { environment } from '../../../environments/environment';
import { AuthResult, CurrentUser, LoginRequest, RegisterRequest } from '../models/auth.models';

const TOKEN_KEY = 'pos.access';
const REFRESH_KEY = 'pos.refresh';
const USER_KEY = 'pos.user';

@Injectable({ providedIn: 'root' })
export class AuthService {
  private http = inject(HttpClient);
  private router = inject(Router);
  private base = environment.apiUrl;

  private accessToken = signal<string | null>(this.read(TOKEN_KEY));
  private refreshToken = signal<string | null>(this.read(REFRESH_KEY));
  readonly currentUser = signal<CurrentUser | null>(this.loadUser());
  readonly isAuthenticated = computed(() => !!this.accessToken() && !!this.currentUser());

  token(): string | null { return this.accessToken(); }
  refreshTokenValue(): string | null { return this.refreshToken(); }

  private read(key: string): string | null {
    return typeof localStorage !== 'undefined' ? localStorage.getItem(key) : null;
  }

  hasPermission(code: string): boolean {
    return this.currentUser()?.permissions.includes(code) ?? false;
  }

  hasAnyRole(...roles: string[]): boolean {
    const set = new Set(this.currentUser()?.roles ?? []);
    return roles.some(r => set.has(r));
  }

  login(req: LoginRequest): Observable<AuthResult> {
    return this.http.post<AuthResult>(`${this.base}/auth/login`, req).pipe(
      tap(res => this.persist(res))
    );
  }

  register(req: RegisterRequest): Observable<{ id: string }> {
    return this.http.post<{ id: string }>(`${this.base}/auth/register`, req);
  }

  refresh(): Observable<AuthResult> {
    return this.http.post<AuthResult>(`${this.base}/auth/refresh`, { refreshToken: this.refreshTokenValue() }).pipe(
      tap(res => this.persist(res))
    );
  }

  me(): Observable<CurrentUser> {
    return this.http.get<CurrentUser>(`${this.base}/auth/me`).pipe(
      tap(u => {
        this.currentUser.set(u);
        if (typeof localStorage !== 'undefined') localStorage.setItem(USER_KEY, JSON.stringify(u));
      })
    );
  }

  logout(): void {
    if (typeof localStorage !== 'undefined') {
      localStorage.removeItem(TOKEN_KEY);
      localStorage.removeItem(REFRESH_KEY);
      localStorage.removeItem(USER_KEY);
    }
    this.accessToken.set(null);
    this.refreshToken.set(null);
    this.currentUser.set(null);
    this.router.navigate(['/auth/login']);
  }

  private persist(res: AuthResult) {
    if (typeof localStorage !== 'undefined') {
      localStorage.setItem(TOKEN_KEY, res.accessToken);
      localStorage.setItem(REFRESH_KEY, res.refreshToken);
    }
    const user: CurrentUser = {
      userId: res.userId,
      username: res.username,
      email: res.email,
      fullName: res.fullName,
      roles: res.roles,
      permissions: res.permissions
    };
    if (typeof localStorage !== 'undefined') localStorage.setItem(USER_KEY, JSON.stringify(user));
    this.accessToken.set(res.accessToken);
    this.refreshToken.set(res.refreshToken);
    this.currentUser.set(user);
  }

  private loadUser(): CurrentUser | null {
    if (typeof localStorage === 'undefined') return null;
    const raw = localStorage.getItem(USER_KEY);
    try { return raw ? JSON.parse(raw) : null; } catch { return null; }
  }
}
