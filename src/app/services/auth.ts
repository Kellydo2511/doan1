import { Injectable, Inject, PLATFORM_ID } from '@angular/core';
import { isPlatformBrowser } from '@angular/common';

@Injectable({ providedIn: 'root' })
export class Auth {

  private TOKEN_KEY = 'token';
  private ROLE_KEY = 'role';

  constructor(@Inject(PLATFORM_ID) private platformId: Object) {}

  private isBrowser(): boolean {
    return isPlatformBrowser(this.platformId);
  }

  login(username: string, password: string): boolean {

    if (!this.isBrowser()) return false;

    if (username === 'admin' && password === '123') {
      localStorage.setItem(this.TOKEN_KEY, 'fake-token');
      localStorage.setItem(this.ROLE_KEY, 'Admin');
      return true;
    }

    if (username === 'manager' && password === '123') {
      localStorage.setItem(this.TOKEN_KEY, 'fake-token');
      localStorage.setItem(this.ROLE_KEY, 'Manager');
      return true;
    }

    if (username === 'staff' && password === '123') {
      localStorage.setItem(this.TOKEN_KEY, 'fake-token');
      localStorage.setItem(this.ROLE_KEY, 'Staff');
      return true;
    }

    return false;
  }

  logout() {
    if (!this.isBrowser()) return;
    localStorage.clear();
  }

  getToken(): string | null {
    if (!this.isBrowser()) return null;
    return localStorage.getItem(this.TOKEN_KEY);
  }

  getRole(): string {
    if (!this.isBrowser()) return '';
    return localStorage.getItem(this.ROLE_KEY) || '';
  }

  isLoggedIn(): boolean {
    return !!this.getToken();
  }
}