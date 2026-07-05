import { Component, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { MatSnackBar, MatSnackBarModule } from '@angular/material/snack-bar';
import { combineLatest, map } from 'rxjs';

import { PosCartItem, ShopService } from '../../../services/shop.service';
import { OrderService } from '../../../services/order.service';
import { formatVnd } from '../../../utils/currency';

@Component({
  selector: 'app-hdbh',
  standalone: true,
  imports: [CommonModule, FormsModule, MatSnackBarModule],
  templateUrl: './hdbh.html',
  styleUrl: './hdbh.scss'
})
export class HdbhComponent {

  private readonly shopService = inject(ShopService);
  private readonly orderService = inject(OrderService);
  private readonly snackBar = inject(MatSnackBar);

  search = '';
  creating = false;

  readonly vm$ = combineLatest([
    this.shopService.cart$,
    this.shopService.currentOrder$,
    this.shopService.isTakeAway$,
    this.shopService.selectedTable$
  ]).pipe(map(([cart, currentOrder, isTakeAway, selectedTable]) => ({
    cart,
    currentOrder,
    isTakeAway,
    selectedTable
  })));

  readonly formatVnd = formatVnd;

  filteredCart(cart: PosCartItem[]): PosCartItem[] {
    const keyword = this.search.trim().toLowerCase();

    if (!keyword) {
      return cart;
    }

    return cart.filter(item => item.name.toLowerCase().includes(keyword));
  }

  cartTotal(cart: PosCartItem[]): number {
    return cart.reduce((total, item) => total + item.price * item.quantity, 0);
  }

  lineTotal(item: PosCartItem): number {
    return item.price * item.quantity;
  }

  removeItem(productId: number): void {
    if (!this.shopService.canModifyCart()) {
      return;
    }

    this.shopService.removeFromCart(productId);
  }

  createOrder(vm: {
    cart: PosCartItem[];
    isTakeAway: boolean;
    selectedTable: number;
  }): void {
    if (this.creating) {
      return;
    }

    if (vm.cart.length === 0) {
      this.snackBar.open('Giỏ hàng trống', 'Đóng', { duration: 2500 });
      return;
    }

    this.creating = true;

    this.orderService.create({
      tableNumber: vm.isTakeAway ? null : vm.selectedTable,
      notes: this.shopService.notes || (vm.isTakeAway ? 'Mang đi' : null),
      items: vm.cart.map(item => ({
        productId: item.productId,
        quantity: item.quantity
      }))
    }).subscribe({
      next: order => {
        this.creating = false;
        this.shopService.setCurrentOrder(order);
        this.shopService.clearCart();
        this.snackBar.open(`Tạo đơn ${order.orderCode} thành công`, 'Đóng', { duration: 2500 });
      },
      error: err => {
        this.creating = false;
        this.snackBar.open(err.message, 'Đóng', { duration: 3000 });
      }
    });
  }
}
