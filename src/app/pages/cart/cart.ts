import { Component } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { Router } from '@angular/router';
import { MatButtonModule } from '@angular/material/button';
import { MatCardModule } from '@angular/material/card';
import { MatSnackBar, MatSnackBarModule } from '@angular/material/snack-bar';

import { Cart } from '../../services/cart';
import { CustomerService } from '../../services/customer.service';
import { formatVnd } from '../../utils/currency';

@Component({
  selector: 'app-cart',
  standalone: true,
  imports: [
    CommonModule,
    FormsModule,
    MatButtonModule,
    MatCardModule,
    MatSnackBarModule
  ],
  templateUrl: './cart.html',
  styleUrl: './cart.scss'
})
export class CustomerCart {

  notes = '';
  submitting = false;

  readonly formatVnd = formatVnd;

  constructor(
    public cart: Cart,
    private customerService: CustomerService,
    private router: Router,
    private snackBar: MatSnackBar
  ) {
    this.notes = this.cart.getNotes();
  }

  onNotesChange(value: string): void {
    this.notes = value;
    this.cart.setNotes(value);
  }

  canIncrease(productId: number): boolean {
    const item = this.cart.getCart().find(x => x.product.id === productId);
    return !!item && item.quantity < item.product.stock;
  }

  order(): void {
    if (this.submitting || this.cart.isEmpty()) {
      return;
    }

    this.submitting = true;

    this.customerService.placeOrder({
      tableNumber: this.cart.getTable(),
      notes: this.notes.trim() || null,
      items: this.cart.getCart().map(item => ({
        productId: item.product.id,
        quantity: item.quantity
      }))
    }).subscribe({
      next: order => {
        this.submitting = false;
        this.cart.rememberOrderCode(order.orderCode);
        this.cart.clear();
        this.snackBar.open(`Đặt món thành công (${order.orderCode})`, 'Đóng', { duration: 3000 });
        this.router.navigate(['/customer/orders'], {
          queryParams: { code: order.orderCode }
        });
      },
      error: err => {
        this.submitting = false;
        this.snackBar.open(err.message, 'Đóng', { duration: 3000 });
      }
    });
  }
}
