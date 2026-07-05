import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';

import { MatCardModule } from '@angular/material/card';
import { MatTableModule } from '@angular/material/table';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatSelectModule } from '@angular/material/select';
import { MatPaginatorModule, PageEvent } from '@angular/material/paginator';
import { MatSnackBar, MatSnackBarModule } from '@angular/material/snack-bar';
import { MatDialog, MatDialogModule } from '@angular/material/dialog';

import { Order } from '../../interfaces/order';
import { OrderService } from '../../services/order.service';
import { formatVnd } from '../../utils/currency';
import { OrderDetailDialog } from './order-detail-dialog/order-detail-dialog';

@Component({
  selector: 'app-orders',
  standalone: true,
  imports: [
    CommonModule,
    FormsModule,
    MatCardModule,
    MatTableModule,
    MatButtonModule,
    MatIconModule,
    MatFormFieldModule,
    MatInputModule,
    MatSelectModule,
    MatPaginatorModule,
    MatSnackBarModule,
    MatDialogModule
  ],
  templateUrl: './orders.html',
  styleUrl: './orders.scss'
})
export class Orders implements OnInit {

  displayedColumns = [
    'orderCode',
    'tableNumber',
    'userFullName',
    'totalAmount',
    'status',
    'createdAt',
    'action'
  ];

  orders: Order[] = [];
  keyword = '';
  statusFilter = '';
  totalCount = 0;
  pageIndex = 0;
  pageSize = 10;

  readonly statusOptions = [
    { value: '', label: 'Tất cả' },
    { value: 'Pending', label: 'Chờ xử lý' },
    { value: 'Paid', label: 'Đã thanh toán' },
    { value: 'Cancelled', label: 'Đã hủy' }
  ];

  readonly formatVnd = formatVnd;

  constructor(
    private orderService: OrderService,
    private dialog: MatDialog,
    private snackBar: MatSnackBar
  ) {}

  ngOnInit(): void {
    this.loadOrders();
  }

  loadOrders(): void {
    this.orderService.getAll({
      search: this.keyword.trim() || undefined,
      status: this.statusFilter || undefined,
      page: this.pageIndex + 1,
      pageSize: this.pageSize
    }).subscribe({
      next: result => {
        this.orders = result.items;
        this.totalCount = result.totalCount;
      },
      error: err => this.showError(err.message)
    });
  }

  search(): void {
    this.pageIndex = 0;
    this.loadOrders();
  }

  onStatusChange(): void {
    this.pageIndex = 0;
    this.loadOrders();
  }

  onPageChange(event: PageEvent): void {
    this.pageIndex = event.pageIndex;
    this.pageSize = event.pageSize;
    this.loadOrders();
  }

  viewDetail(order: Order): void {
    this.orderService.getById(order.id).subscribe({
      next: detail => {
        this.dialog.open(OrderDetailDialog, {
          width: '560px',
          data: detail
        });
      },
      error: err => this.showError(err.message)
    });
  }

  tableLabel(order: Order): string {
    return order.tableNumber ? `Bàn ${order.tableNumber}` : 'Take away';
  }

  staffLabel(order: Order): string {
    return order.userFullName || 'Khách (QR)';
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

  private showError(message: string): void {
    this.snackBar.open(message, 'Đóng', { duration: 3000 });
  }
}
