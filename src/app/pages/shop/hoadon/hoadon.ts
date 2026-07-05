import { Component, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { MatSnackBar, MatSnackBarModule } from '@angular/material/snack-bar';

import { ShopService } from '../../../services/shop.service';
import { PaymentService } from '../../../services/payment.service';
import { Auth } from '../../../services/auth';
import { Order } from '../../../interfaces/order';
import { PaymentMethod } from '../../../interfaces/payment';
import { formatVnd } from '../../../utils/currency';

@Component({
  selector: 'app-hoadon',
  standalone: true,
  imports: [CommonModule, MatSnackBarModule],
  templateUrl: './hoadon.html',
  styleUrl: './hoadon.scss'
})
export class HoadonComponent {

  readonly shopService = inject(ShopService);
  private readonly paymentService = inject(PaymentService);
  private readonly auth = inject(Auth);
  private readonly snackBar = inject(MatSnackBar);

  paying = false;

  readonly formatVnd = formatVnd;

  cashierName(): string {
    return this.auth.getUser()?.fullName || this.auth.getUser()?.username || '';
  }

  formatDateTime(value?: string | null): string {
    if (!value) {
      return new Date().toLocaleString('vi-VN');
    }

    return new Date(value).toLocaleString('vi-VN');
  }

  pay(order: Order, method: PaymentMethod, printAfter = false): void {
    if (this.paying || order.status !== 'Pending') {
      return;
    }

    this.paying = true;

    this.paymentService.pay({
      orderId: order.id,
      paymentMethod: method
    }).subscribe({
      next: payment => {
        this.paying = false;
        this.shopService.resetAfterPayment();

        const methodLabel = method === 'Cash' ? 'Tiền mặt' : 'Chuyển khoản';
        let message = `Thanh toán ${methodLabel} thành công (${payment.orderCode})`;

        if (printAfter) {
          message += ' — Đã gửi lệnh in hóa đơn';
        }

        this.snackBar.open(message, 'Đóng', { duration: 3000 });
      },
      error: err => {
        this.paying = false;
        this.snackBar.open(err.message, 'Đóng', { duration: 3000 });
      }
    });
  }
}
