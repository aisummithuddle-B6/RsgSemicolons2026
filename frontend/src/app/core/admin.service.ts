import { HttpClient } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';
import { AdminDashboard, PermissionItem, RoleItem, UserItem } from './models';

@Injectable({ providedIn: 'root' })
export class AdminService {
  private readonly http = inject(HttpClient);
  private readonly apiBaseUrl = 'http://localhost:5256/api/admin';

  getDashboard(): Observable<AdminDashboard> {
    return this.http.get<AdminDashboard>(`${this.apiBaseUrl}/dashboard`);
  }

  getPermissions(): Observable<PermissionItem[]> {
    return this.http.get<PermissionItem[]>(`${this.apiBaseUrl}/permissions`);
  }

  getRoles(): Observable<RoleItem[]> {
    return this.http.get<RoleItem[]>(`${this.apiBaseUrl}/roles`);
  }

  saveRole(payload: {
    roleId?: string | null;
    roleCode?: string;
    roleName?: string;
    status?: string;
    isSystemRole?: boolean;
    permissionCodes: string[];
  }): Observable<RoleItem> {
    return this.http.post<RoleItem>(`${this.apiBaseUrl}/roles`, payload);
  }

  getUsers(): Observable<UserItem[]> {
    return this.http.get<UserItem[]>(`${this.apiBaseUrl}/users`);
  }

  saveUser(payload: {
    userId?: string | null;
    userName: string;
    displayName: string;
    email: string;
    personaType: string;
    status: string;
    password: string;
    roleCodes: string[];
  }): Observable<UserItem> {
    return this.http.post<UserItem>(`${this.apiBaseUrl}/users`, payload);
  }
}
