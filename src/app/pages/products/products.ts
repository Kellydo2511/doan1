import {
  Component,
  ViewChild,
  AfterViewInit,
  OnInit
} from '@angular/core';

import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';

import {
  MatTableDataSource,
  MatTableModule
} from '@angular/material/table';

import {
  MatPaginator,
  MatPaginatorModule,
  PageEvent
} from '@angular/material/paginator';

import {
  MatSort,
  MatSortModule
} from '@angular/material/sort';

import { MatCardModule } from '@angular/material/card';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';
import {
  MatDialog,
  MatDialogModule
} from '@angular/material/dialog';

import {
  MatSnackBar,
  MatSnackBarModule
} from '@angular/material/snack-bar';

import { MatInputModule } from '@angular/material/input';
import { MatFormFieldModule } from '@angular/material/form-field';

import { Product } from '../../interfaces/product';
import { ProductDialog } from './product-dialog/product-dialog';
import { ConfirmDialog } from '../../shared/confirm-dialog/confirm-dialog';
import { ProductService } from '../../services/product.service';

@Component({
  selector: 'app-products',
  standalone: true,
  imports: [
    CommonModule,
    FormsModule,
    MatTableModule,
    MatPaginatorModule,
    MatSortModule,
    MatCardModule,
    MatButtonModule,
    MatIconModule,
    MatDialogModule,
    MatSnackBarModule,
    MatInputModule,
    MatFormFieldModule
  ],
  templateUrl: './products.html',
  styleUrl: './products.scss'
})
export class Products implements OnInit, AfterViewInit {

  displayedColumns = [
    'image',
    'name',
    'categoryName',
    'price',
    'stock',
    'action'
  ];

  dataSource = new MatTableDataSource<Product>([]);
  keyword = '';
  totalCount = 0;
  pageIndex = 0;
  pageSize = 10;

  @ViewChild(MatPaginator)
  paginator!: MatPaginator;

  @ViewChild(MatSort)
  sort!: MatSort;

  constructor(
    private productService: ProductService,
    private dialog: MatDialog,
    private snackBar: MatSnackBar
  ) {}

  ngOnInit(): void {
    this.loadProducts();
  }

  ngAfterViewInit(): void {
    this.dataSource.sort = this.sort;
  }

  loadProducts(): void {
    this.productService.getAll({
      search: this.keyword.trim() || undefined,
      page: this.pageIndex + 1,
      pageSize: this.pageSize
    }).subscribe({
      next: result => {
        this.dataSource.data = result.items;
        this.totalCount = result.totalCount;
      },
      error: err => this.showError(err.message)
    });
  }

  search(): void {
    this.pageIndex = 0;

    if (this.paginator) {
      this.paginator.firstPage();
    }

    this.loadProducts();
  }

  onPageChange(event: PageEvent): void {
    this.pageIndex = event.pageIndex;
    this.pageSize = event.pageSize;
    this.loadProducts();
  }

  add(): void {
    const dialogRef = this.dialog.open(ProductDialog, {
      width: '600px'
    });

    dialogRef.afterClosed().subscribe(result => {
      if (!result) {
        return;
      }

      this.productService.create(result).subscribe({
        next: () => {
          this.loadProducts();
          this.snackBar.open('Thêm sản phẩm thành công', 'Đóng', { duration: 2000 });
        },
        error: err => this.showError(err.message)
      });
    });
  }

  edit(product: Product): void {
    this.productService.getById(product.id).subscribe({
      next: fullProduct => this.openEditDialog(fullProduct),
      error: err => this.showError(err.message)
    });
  }

  private openEditDialog(product: Product): void {
    const dialogRef = this.dialog.open(ProductDialog, {
      width: '600px',
      data: product
    });

    dialogRef.afterClosed().subscribe(result => {
      if (!result) {
        return;
      }

      this.productService.update(product.id, result).subscribe({
        next: () => {
          this.loadProducts();
          this.snackBar.open('Cập nhật sản phẩm thành công', 'Đóng', { duration: 2000 });
        },
        error: err => this.showError(err.message)
      });
    });
  }

  delete(id: number): void {
    const dialogRef = this.dialog.open(ConfirmDialog);

    dialogRef.afterClosed().subscribe(confirmed => {
      if (!confirmed) {
        return;
      }

      this.productService.delete(id).subscribe({
        next: () => {
          this.loadProducts();
          this.snackBar.open('Xóa thành công', 'Đóng', { duration: 2000 });
        },
        error: err => this.showError(err.message)
      });
    });
  }

  private showError(message: string): void {
    this.snackBar.open(message, 'Đóng', { duration: 3000 });
  }
}
