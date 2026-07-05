import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { MatSnackBar, MatSnackBarModule } from '@angular/material/snack-bar';

import { Product } from '../../../interfaces/product';
import { ProductService } from '../../../services/product.service';
import { ShopService } from '../../../services/shop.service';
import { formatVnd } from '../../../utils/currency';

@Component({
  selector: 'app-content',
  standalone: true,
  imports: [CommonModule, FormsModule, MatSnackBarModule],
  templateUrl: './content.html',
  styleUrl: './content.scss'
})
export class ContentComponent implements OnInit {

  products: Product[] = [];
  filteredProducts: Product[] = [];
  categories: string[] = [];
  selectedCategory = '';
  search = '';
  loading = false;

  readonly formatVnd = formatVnd;

  constructor(
    private productService: ProductService,
    private shopService: ShopService,
    private snackBar: MatSnackBar
  ) {}

  ngOnInit(): void {
    this.loadProducts();
  }

  loadProducts(): void {
    this.loading = true;

    this.productService.getAll({
      page: 1,
      pageSize: 100,
      sortBy: 'name',
      sortDirection: 'asc'
    }).subscribe({
      next: result => {
        this.products = result.items.filter(product => product.isActive && product.stock > 0);
        this.categories = [...new Set(this.products.map(product => product.categoryName))].sort();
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

  addProduct(product: Product): void {
    if (!this.shopService.canModifyCart()) {
      this.snackBar.open('Đơn đã tạo — hãy thanh toán hoặc hủy trước khi thêm món', 'Đóng', { duration: 3000 });
      return;
    }

    this.shopService.addToCart(product);
    this.snackBar.open(`Đã thêm ${product.name}`, 'Đóng', { duration: 1500 });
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
