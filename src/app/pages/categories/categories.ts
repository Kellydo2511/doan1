import { Component } from '@angular/core';
import { CommonModule } from '@angular/common';

import { MatCardModule } from '@angular/material/card';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';
import { MatDialog } from '@angular/material/dialog';
import { MatSnackBar } from '@angular/material/snack-bar';

import { CategoryDialog } from './category-dialog/category-dialog';

export interface Category {
  id: number;
  name: string;
  status: boolean;
}

@Component({
  selector: 'app-categories',
  standalone: true,
  imports: [
    CommonModule,
    MatCardModule,
    MatButtonModule,
    MatIconModule
  ],
  templateUrl: './categories.html',
  styleUrl: './categories.scss',
})
export class Categories {

  categories: Category[] = [
    { id: 1, name: 'Cà phê', status: true },
    { id: 2, name: 'Trà', status: true },
    { id: 3, name: 'Đá xay', status: true },
    { id: 4, name: 'Nước ép', status: true }
  ];

  constructor(
    private dialog: MatDialog,
    private snackBar: MatSnackBar
  ) {}

  // ➕ Add
  add() {
    const dialogRef = this.dialog.open(CategoryDialog, {
      width: '400px'
    });

    dialogRef.afterClosed().subscribe(result => {
      if (!result) return;

      result.id = Date.now();

      this.categories = [
        ...this.categories,
        result
      ];

      this.snackBar.open('Thêm danh mục thành công', 'Đóng', {
        duration: 2000
      });
    });
  }

  // ✏️ Edit
  edit(category: Category) {
    const dialogRef = this.dialog.open(CategoryDialog, {
      width: '400px',
      data: category
    });

    dialogRef.afterClosed().subscribe(result => {
      if (!result) return;

      this.categories = this.categories.map(c =>
        c.id === result.id ? result : c
      );
    });
  }

  // ❌ Delete
  delete(id: number) {
    this.categories = this.categories.filter(c => c.id !== id);

    this.snackBar.open('Xóa thành công', 'Đóng', {
      duration: 2000
    });
  }
}