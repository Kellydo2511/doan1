import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { ActivatedRoute, RouterLink } from '@angular/router';
import { MatCardModule } from '@angular/material/card';
import { MatButtonModule } from '@angular/material/button';
import { MatSnackBar, MatSnackBarModule } from '@angular/material/snack-bar';

import { Cart } from '../../services/cart';
import { CustomerService } from '../../services/customer.service';
import { Product } from '../../interfaces/product';
import { formatVnd } from '../../utils/currency';

@Component({
  selector: 'app-customer-menu',
  standalone: true,
  imports: [
    CommonModule,
    FormsModule,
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
  products: Product[] = [];
  filteredProducts: Product[] = [];
  categories: string[] = [];
  selectedCategory = '';
  search = '';
  loading = false;

  readonly formatVnd = formatVnd;

  constructor(
    private route: ActivatedRoute,
    public cartService: Cart,
    private customerService: CustomerService,
    private snackBar: MatSnackBar
  ) {}

  ngOnInit(): void {
    this.route.queryParams.subscribe(params => {
      const table = Number(params['table']) || this.cartService.getTable();
      this.table = table;
      this.cartService.setTable(table);
    });

    this.loadMenu();
  }

  loadMenu(): void {
    this.loading = true;

    this.customerService.getMenu().subscribe({
      next: products => {
        this.products = products;
        this.categories = [...new Set(products.map(product => product.categoryName))].sort();
        this.applyFilter();
        this.loading = false;
      },
      error: err => {
        this.loading = false;
        this.snackBar.open(err.message, 'Đóng', { duration: 3000 });
      }
    });
  }

  onSearchChange(): void {
    this.applyFilter();
  }

  onCategoryChange(): void {
    this.applyFilter();
  }

  add(product: Product): void {
    this.cartService.addToCart(product);
    this.snackBar.open('Đã thêm vào giỏ', 'Đóng', { duration: 2000 });
  }

  productImage(product: Product): string | null {
    return product.imageUrl || null;
  }

  cartCount(): number {
    return this.cartService.getCart().reduce((sum, item) => sum + item.quantity, 0);
  }

  private applyFilter(): void {
    const keyword = this.search.trim().toLowerCase();

    this.filteredProducts = this.products.filter(product => {
      const matchesCategory = !this.selectedCategory || product.categoryName === this.selectedCategory;
      const matchesSearch = !keyword || product.name.toLowerCase().includes(keyword);
      return matchesCategory && matchesSearch;
    });
  }
}
