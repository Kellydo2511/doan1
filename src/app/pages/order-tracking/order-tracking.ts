import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { ActivatedRoute } from '@angular/router';
import { MatCardModule } from '@angular/material/card';
import { MatButtonModule } from '@angular/material/button';
import { MatSnackBar, MatSnackBarModule } from '@angular/material/snack-bar';
import { catchError, forkJoin, of } from 'rxjs';

import { Cart } from '../../services/cart';
import { CustomerService } from '../../services/customer.service';
import { Order } from '../../interfaces/order';
import { formatVnd } from '../../utils/currency';

@Component({
  selector: 'app-order-tracking',
  standalone: true,
  imports: [
    CommonModule,
    FormsModule,
    MatCardModule,
    MatButtonModule,
    MatSnackBarModule
  ],
  templateUrl: './order-tracking.html',
  styleUrl: './order-tracking.scss'
})
export class OrderTracking implements OnInit {

  orders: Order[] = [];
  lookupCode = '';
  loading = false;

  readonly formatVnd = formatVnd;

  constructor(
    private route: ActivatedRoute,
    public cart: Cart,
    private customerService: CustomerService,
    private snackBar: MatSnackBar
  ) {}

  ngOnInit(): void {
    this.route.queryParams.subscribe(params => {
      if (params['code']) {
        this.lookupCode = params['code'];
      }

      this.loadOrders();
    });
  }

  loadOrders(): void {
    const codes = this.lookupCode
      ? [this.lookupCode, ...this.cart.getTrackedOrderCodes().filter(code => code !== this.lookupCode)]
      : this.cart.getTrackedOrderCodes();

    const uniqueCodes = [...new Set(codes)];

    if (uniqueCodes.length === 0) {
      this.orders = [];
      return;
    }

    this.loading = true;

    forkJoin(
      uniqueCodes.map(code =>
        this.customerService.trackOrder(code).pipe(
          catchError(() => of(null))
        )
      )
    ).subscribe({
      next: orders => {
        this.orders = orders.filter((order): order is Order => order !== null);
        this.loading = false;
      },
      error: err => {
        this.loading = false;
        this.snackBar.open(err.message, 'Đóng', { duration: 3000 });
      }
    });
  }

  trackByCode(): void {
    const code = this.lookupCode.trim();

    if (!code) {
      return;
    }

    this.cart.rememberOrderCode(code);
    this.loadOrders();
  }

  statusLabel(status: string): string {
    switch (status) {
      case 'Pending':
        return 'Đang chờ pha chế';
      case 'Paid':
        return 'Đã hoàn thành';
      case 'Cancelled':
        return 'Đã hủy';
      default:
        return status;
    }
  }

  statusClass(status: string): string {
    switch (status) {
      case 'Pending':
        return 'pending';
      case 'Paid':
        return 'paid';
      case 'Cancelled':
        return 'cancelled';
      default:
        return '';
    }
  }

  formatDate(value: string): string {
    return new Date(value).toLocaleString('vi-VN');
  }
}
