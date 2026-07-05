import { Component, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { combineLatest, map } from 'rxjs';

import { ShopService } from '../../../services/shop.service';
import { formatVnd } from '../../../utils/currency';

@Component({
  selector: 'app-order-item',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './order-item.html',
  styleUrl: './order-item.scss'
})
export class OrderItemComponent {

  readonly shopService = inject(ShopService);

  readonly vm$ = combineLatest([
    this.shopService.isTakeAway$,
    this.shopService.cart$,
    this.shopService.notes$
  ]).pipe(map(([isTakeAway, cart, notes]) => ({ isTakeAway, cart, notes })));

  readonly formatVnd = formatVnd;

  selectTakeAway(): void {
    this.shopService.selectTakeAway();
  }

  onNotesChange(value: string): void {
    this.shopService.setNotes(value);
  }

  cartTotal(cart: ShopService['cart']): number {
    return cart.reduce((total, item) => total + item.price * item.quantity, 0);
  }

  todayLabel(): string {
    return new Date().toLocaleDateString('vi-VN');
  }
}
