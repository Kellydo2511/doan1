import { Component, OnInit, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { combineLatest, map } from 'rxjs';

import { ShopService } from '../../../services/shop.service';
import { OrderService } from '../../../services/order.service';

@Component({
  selector: 'app-ban',
  standalone: true,
  imports: [CommonModule],
  templateUrl: './ban.html',
  styleUrl: './ban.scss'
})
export class BanComponent implements OnInit {

  readonly shopService = inject(ShopService);
  private readonly orderService = inject(OrderService);

  readonly vm$ = combineLatest([
    this.shopService.isTakeAway$,
    this.shopService.selectedTable$
  ]).pipe(map(([isTakeAway, selectedTable]) => ({ isTakeAway, selectedTable })));

  ngOnInit(): void {
    this.loadPendingOrder(this.shopService.selectedTable);
  }

  selectTable(tableNumber: number): void {
    this.shopService.selectTable(tableNumber);
    this.loadPendingOrder(tableNumber);
  }

  private loadPendingOrder(tableNumber: number): void {
    this.orderService.getPendingByTable(tableNumber).subscribe({
      next: order => this.shopService.setCurrentOrder(order),
      error: () => this.shopService.setCurrentOrder(null)
    });
  }
}
