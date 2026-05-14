import { HttpClient } from '@angular/common/http';
import { Injectable, computed, inject, signal } from '@angular/core';
import { Observable, tap } from 'rxjs';
import { CurrentUser, LoginResponse } from './models';

@Injectable({ providedIn: 'root' })
export class AuthService {
  private readonly http = inject(HttpClient);
  private readonly apiBaseUrl = 'http://localhost:5256/api';
  private readonly storageKey = 'rmis.phase1.session';

  private readonly tokenState = signal<string | null>(null);
  private readonly userState = signal<CurrentUser | null>(null);

  readonly user = this.userState.asReadonly();
  readonly token = this.tokenState.asReadonly();
  readonly isAuthenticated = computed(() => !!this.tokenState() && !!this.userState());

  constructor() {
    const raw = localStorage.getItem(this.storageKey);
    if (!raw) {
      return;
    }

    try {
      const parsed = JSON.parse(raw) as LoginResponse;
      this.tokenState.set(parsed.accessToken);
      this.userState.set(parsed.user);
    } catch {
      localStorage.removeItem(this.storageKey);
    }
  }

  login(tenantCode: string, userName: string, password: string): Observable<LoginResponse> {
    return this.http
      .post<LoginResponse>(`${this.apiBaseUrl}/auth/login`, { tenantCode, userName, password })
      .pipe(
        tap((response) => {
          this.tokenState.set(response.accessToken);
          this.userState.set(response.user);
          localStorage.setItem(this.storageKey, JSON.stringify(response));
        }),
      );
  }

  logout(): void {
    this.tokenState.set(null);
    this.userState.set(null);
    localStorage.removeItem(this.storageKey);
  }

  hasPermission(permissionCode: string): boolean {
    return this.userState()?.permissions.includes(permissionCode) ?? false;
  }
}
