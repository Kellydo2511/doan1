import { Component, Inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { MAT_DIALOG_DATA, MatDialogModule } from '@angular/material/dialog';
import { MatButtonModule } from '@angular/material/button';

import { Order } from '../../../interfaces/order';
import { formatVnd } from '../../../utils/currency';

@Component({
  selector: 'app-order-detail-dialog',
  standalone: true,
  imports: [CommonModule, MatDialogModule, MatButtonModule],
  templateUrl: './order-detail-dialog.html',
  styleUrl: './order-detail-dialog.scss'
})
export class OrderDetailDialog {

  readonly formatVnd = formatVnd;

  constructor(@Inject(MAT_DIALOG_DATA) public order: Order) {}

  tableLabel(): string {
    return this.order.tableNumber ? `Bàn ${this.order.tableNumber}` : 'Take away / QR';
  }

  staffLabel(): string {
    return this.order.userFullName || 'Khách (QR)';
  }

  statusLabel(status: string): string {
    switch (status) {
      case 'Pending':
        return 'Chờ xử lý';
      case 'Paid':
        return 'Đã thanh toán';
      case 'Cancelled':
        return 'Đã hủy';
      default:
        return status;
    }
  }

  formatDate(value: string): string {
    return new Date(value).toLocaleString('vi-VN');
  }
}
