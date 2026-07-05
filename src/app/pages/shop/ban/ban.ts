import { Component, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { combineLatest, map } from 'rxjs';

import { ShopService } from '../../../services/shop.service';

@Component({
  selector: 'app-ban',
  standalone: true,
  imports: [CommonModule],
  templateUrl: './ban.html',
  styleUrl: './ban.scss'
})
export class BanComponent {

  readonly shopService = inject(ShopService);

  readonly vm$ = combineLatest([
    this.shopService.isTakeAway$,
    this.shopService.selectedTable$
  ]).pipe(map(([isTakeAway, selectedTable]) => ({ isTakeAway, selectedTable })));

  selectTable(tableNumber: number): void {
    this.shopService.selectTable(tableNumber);
  }
}
