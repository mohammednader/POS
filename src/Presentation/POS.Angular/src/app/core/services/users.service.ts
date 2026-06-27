import { Injectable, inject } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';

export interface UserListItem {
  id: string;
  username: string;
  email: string;
  fullName: string;
  phoneNumber?: string | null;
  isActive: boolean;
  lastLoginAt?: string | null;
  roles: string[];
  createdAt: string;
}

export interface UserDetails extends UserListItem {
  defaultWarehouseId?: string | null;
  mustChangePassword: boolean;
  failedLoginAttempts: number;
  lockedOutUntil?: string | null;
  updatedAt?: string | null;
}

export interface CreateUserPayload {
  username: string;
  email: string;
  fullName: string;
  password: string;
  phoneNumber?: string | null;
  defaultWarehouseId?: string | null;
  mustChangePassword: boolean;
  roles: string[];
}

export interface UpdateUserPayload {
  id: string;
  email: string;
  fullName: string;
  phoneNumber?: string | null;
  defaultWarehouseId?: string | null;
  roles: string[];
}

@Injectable({ providedIn: 'root' })
export class UsersService {
  private http = inject(HttpClient);
  private base = `${environment.apiUrl}/users`;

  list(search?: string): Observable<UserListItem[]> {
    let params = new HttpParams();
    if (search) params = params.set('search', search);
    return this.http.get<UserListItem[]>(this.base, { params });
  }
  get(id: string): Observable<UserDetails> { return this.http.get<UserDetails>(`${this.base}/${id}`); }
  create(payload: CreateUserPayload): Observable<{ id: string }> { return this.http.post<{ id: string }>(this.base, payload); }
  update(payload: UpdateUserPayload): Observable<void> { return this.http.put<void>(`${this.base}/${payload.id}`, payload); }
  delete(id: string): Observable<void> { return this.http.delete<void>(`${this.base}/${id}`); }
  setActive(id: string, isActive: boolean): Observable<void> { return this.http.post<void>(`${this.base}/${id}/active`, { isActive }); }
  resetPassword(id: string, newPassword: string, mustChangePassword = true): Observable<void> {
    return this.http.post<void>(`${this.base}/${id}/reset-password`, { newPassword, mustChangePassword });
  }
}
