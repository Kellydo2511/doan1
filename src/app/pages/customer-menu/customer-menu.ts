import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';

import { ActivatedRoute, RouterLink } from '@angular/router';

import { MatCardModule } from '@angular/material/card';
import { MatButtonModule } from '@angular/material/button';
import { MatSnackBar, MatSnackBarModule } from '@angular/material/snack-bar';

import { Cart } from '../../services/cart';
import { Product } from '../../interfaces/product';

@Component({
  selector: 'app-customer-menu',
  standalone: true,
  imports: [
    CommonModule,
    RouterLink,
    MatCardModule,
    MatButtonModule,
    MatSnackBarModule
  ],
  templateUrl: './customer-menu.html',
  styleUrl: './customer-menu.scss'
})
export class CustomerMenu implements OnInit {

  table = 1;

  constructor(
    private route: ActivatedRoute,
    public cartService: Cart,
    private snackBar: MatSnackBar
  ) {}

  ngOnInit() {
    this.route.queryParams.subscribe(params => {
      this.table = +params['table'] || 1;
    });
  }

  // Dữ liệu demo (sau này thay bằng API)
  products: Product[] = [
    {
      id: 1,
      name: 'Cà phê sữa',
      categoryId: 1,
      categoryName: 'Cà phê',
      price: 30000,
      quantity: 100,
      description: '',
      image: 'https://images.unsplash.com/photo-1509042239860-f550ce710b93',
      status: true
    },
    {
      id: 2,
      name: 'Trà đào',
      categoryId: 2,
      categoryName: 'Trà',
      price: 40000,
      quantity: 100,
      description: '',
      image: 'https://images.unsplash.com/photo-1556679343-c7306c1976bc',
      status: true
    },
    {
      id: 3,
      name: 'Bạc xỉu',
      categoryId: 1,
      categoryName: 'Cà phê',
      price: 35000,
      quantity: 100,
      description: '',
      image: 'https://images.unsplash.com/photo-1495474472287-4d71bcdd2085',
      status: true
    }
  ];

  // ✔️ CHỈ GIỮ 1 HÀM ADD
  add(product: Product) {

    this.cartService.addToCart(product);

    this.snackBar.open(
      'Đã thêm vào giỏ',
      'Đóng',
      {
        duration: 2000
      }
    );
  }
}