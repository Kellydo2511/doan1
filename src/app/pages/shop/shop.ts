import { Component, inject } from '@angular/core';
import { Router, RouterLink } from '@angular/router';

import { OrderItemComponent } from './order-item/order-item';
import { ContentComponent } from './content/content';
import { HoadonComponent } from './hoadon/hoadon';
import { BanComponent } from './ban/ban';
import { HdbhComponent } from './hdbh/hdbh';
import { Auth } from '../../services/auth';

@Component({
  selector: 'app-sale',
  standalone: true,
  templateUrl: './shop.html',
  styleUrl: './shop.scss',
  imports: [
    RouterLink,
    OrderItemComponent,
    ContentComponent,
    HoadonComponent,
    BanComponent,
    HdbhComponent
  ]
})
export class Shop {

  private readonly auth = inject(Auth);
  private readonly router = inject(Router);

  isAdmin(): boolean {
    return this.auth.getRole() === 'Admin';
  }

  logout(): void {
    this.auth.logout();
    this.router.navigate(['/login']);
  }
}
