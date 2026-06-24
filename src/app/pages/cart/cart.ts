import { Component } from '@angular/core';
import { CommonModule } from '@angular/common';

import { Router } from '@angular/router';

import { MatButtonModule }
from '@angular/material/button';

import { MatCardModule }
from '@angular/material/card';

import { Cart } from '../../services/cart';


@Component({
  selector: 'app-cart',
  standalone: true,
  imports: [
    CommonModule,
    MatButtonModule,
    MatCardModule
  ],
  templateUrl: './cart.html',
  styleUrl: './cart.scss'
})
export class cart {

  constructor(
    public cart:
    Cart,
    private router: Router
  ) {}

  order() {

    alert(
      'Đặt món thành công'
    );

    this.router.navigate(
      ['/tracking']
    );

  }

}