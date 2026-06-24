import {
  Component,
  ViewChild,
  AfterViewInit
} from '@angular/core';

import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';

import {
  MatTableDataSource,
  MatTableModule
} from '@angular/material/table';

import {
  MatPaginator,
  MatPaginatorModule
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
export class Products
  implements AfterViewInit {

  displayedColumns = [
    'image',
    'name',
    'categoryName',
    'price',
    'quantity',
    'action'
  ];

  dataSource =
    new MatTableDataSource<Product>([
      {
        id: 1,
        name: 'Cà phê sữa',
        categoryId: 1,
        categoryName: 'Cà phê',
        price: 30000,
        quantity: 50,
        description: '',
        image: '',
        status: true
      }
    ]);

  keyword = '';

  @ViewChild(MatPaginator)
  paginator!: MatPaginator;

  @ViewChild(MatSort)
  sort!: MatSort;

  constructor(
    private dialog: MatDialog,
    private snackBar: MatSnackBar
  ) {}

  ngAfterViewInit() {

    this.dataSource.paginator =
      this.paginator;

    this.dataSource.sort =
      this.sort;

  }

  search() {

    this.dataSource.filter =
      this.keyword
        .trim()
        .toLowerCase();

  }

  add() {

    const dialogRef =
      this.dialog.open(
        ProductDialog,
        {
          width: '600px'
        }
      );

    dialogRef.afterClosed()
      .subscribe(result => {

        if (!result) {
          return;
        }

        result.id =
          Date.now();

        this.dataSource.data = [
          ...this.dataSource.data,
          result
        ];

        this.snackBar.open(
          'Thêm sản phẩm thành công',
          'Đóng',
          {
            duration: 2000
          }
        );

      });

  }

  edit(product: Product) {

    const dialogRef =
      this.dialog.open(
        ProductDialog,
        {
          width: '600px',
          data: product
        }
      );

    dialogRef.afterClosed()
      .subscribe(result => {

        if (!result) {
          return;
        }

        this.dataSource.data =
          this.dataSource.data.map(
            x =>
              x.id === result.id
                ? result
                : x
          );

      });

  }

  delete(id: number) {

    const dialogRef =
      this.dialog.open(
        ConfirmDialog
      );

    dialogRef.afterClosed()
      .subscribe(result => {

        if (!result) {
          return;
        }

        this.dataSource.data =
          this.dataSource.data.filter(
            x => x.id !== id
          );

        this.snackBar.open(
          'Xóa thành công',
          'Đóng',
          {
            duration: 2000
          }
        );

      });

  }

}