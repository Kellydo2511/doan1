import { Injectable } from '@angular/core';
import { CanActivate, ActivatedRouteSnapshot, Router } from '@angular/router';
import { Auth } from './auth';

@Injectable({ providedIn: 'root' })
export class AuthGuard implements CanActivate {

  constructor(
    private auth: Auth,
    private router: Router
  ) {}

  canActivate(route: ActivatedRouteSnapshot): boolean {

    const token = this.auth.getToken();
    const role = this.auth.getRole();

    const roles = route.data['roles'] as string[];

    if (!token) {
      this.router.navigate(['/login']);
      return false;
    }

    if (roles && !roles.includes(role)) {
      this.router.navigate(['/no-access']);
      return false;
    }

    return true;
  }
}