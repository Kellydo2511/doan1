import { Injectable, Inject, PLATFORM_ID } from '@angular/core';
import { isPlatformBrowser } from '@angular/common';
import { Observable, tap } from 'rxjs';

import { ApiService } from './api.service';
import {
  AuthResponse,
  AuthUser,
  ChangePasswordRequest,
  LoginRequest
} from '../interfaces/auth';

@Injectable({ providedIn: 'root' })
export class Auth {

  private readonly TOKEN_KEY = 'token';
  private readonly ROLE_KEY = 'role';
  private readonly USER_KEY = 'user';

  constructor(
    @Inject(PLATFORM_ID) private platformId: Object,
    private api: ApiService
  ) {}

  login(username: string, password: string): Observable<AuthResponse> {
    const payload: LoginRequest = { username, password };

    return this.api.post<AuthResponse>('/api/auth/login', payload).pipe(
      tap(response => this.saveSession(response))
    );
  }

  getMe(): Observable<AuthUser> {
    return this.api.get<AuthUser>('/api/auth/me').pipe(
      tap(user => this.saveUser(user))
    );
  }

  changePassword(request: ChangePasswordRequest): Observable<null> {
    return this.api.post<null>('/api/auth/change-password', request);
  }

  logout(): void {
    if (!this.isBrowser()) {
      return;
    }

    localStorage.removeItem(this.TOKEN_KEY);
    localStorage.removeItem(this.ROLE_KEY);
    localStorage.removeItem(this.USER_KEY);
  }

  getToken(): string | null {
    if (!this.isBrowser()) {
      return null;
    }

    return localStorage.getItem(this.TOKEN_KEY);
  }

  getRole(): string {
    if (!this.isBrowser()) {
      return '';
    }

    return localStorage.getItem(this.ROLE_KEY) || '';
  }

  getUser(): AuthUser | null {
    if (!this.isBrowser()) {
      return null;
    }

    const raw = localStorage.getItem(this.USER_KEY);

    if (!raw) {
      return null;
    }

    try {
      return JSON.parse(raw) as AuthUser;
    } catch {
      return null;
    }
  }

  isLoggedIn(): boolean {
    return !!this.getToken();
  }

  private saveSession(response: AuthResponse): void {
    if (!this.isBrowser()) {
      return;
    }

    localStorage.setItem(this.TOKEN_KEY, response.auth.token);
    localStorage.setItem(this.ROLE_KEY, response.user.role);
    this.saveUser(response.user);
  }

  private saveUser(user: AuthUser): void {
    if (!this.isBrowser()) {
      return;
    }

    localStorage.setItem(this.USER_KEY, JSON.stringify(user));
    localStorage.setItem(this.ROLE_KEY, user.role);
  }

  private isBrowser(): boolean {
    return isPlatformBrowser(this.platformId);
  }
}
