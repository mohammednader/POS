import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';

export interface RoleListItem {
  id: string;
  name: string;
  description?: string | null;
  isSystemRole: boolean;
  permissionCount: number;
  userCount: number;
}

export interface RoleDetails {
  id: string;
  name: string;
  description?: string | null;
  isSystemRole: boolean;
  permissions: string[];
}

export interface PermissionGroup { group: string; permissions: string[]; }

export interface CreateRolePayload {
  name: string;
  description?: string | null;
  permissions: string[];
}

export interface UpdateRolePayload extends CreateRolePayload { id: string; }

@Injectable({ providedIn: 'root' })
export class RolesService {
  private http = inject(HttpClient);
  private base = `${environment.apiUrl}/roles`;

  list(): Observable<RoleListItem[]> { return this.http.get<RoleListItem[]>(this.base); }
  get(id: string): Observable<RoleDetails> { return this.http.get<RoleDetails>(`${this.base}/${id}`); }
  permissions(): Observable<PermissionGroup[]> { return this.http.get<PermissionGroup[]>(`${this.base}/permissions`); }
  create(payload: CreateRolePayload): Observable<{ id: string }> { return this.http.post<{ id: string }>(this.base, payload); }
  update(payload: UpdateRolePayload): Observable<void> { return this.http.put<void>(`${this.base}/${payload.id}`, payload); }
  delete(id: string): Observable<void> { return this.http.delete<void>(`${this.base}/${id}`); }
}
