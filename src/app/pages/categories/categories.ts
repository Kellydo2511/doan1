import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';

import { MatCardModule } from '@angular/material/card';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';
import { MatDialog } from '@angular/material/dialog';
import { MatSnackBar } from '@angular/material/snack-bar';

import { CategoryDialog } from './category-dialog/category-dialog';
import { ConfirmDialog } from '../../shared/confirm-dialog/confirm-dialog';
import { CategoryService } from '../../services/category.service';
import { Category } from '../../interfaces/category';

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
export class Categories implements OnInit {

  categories: Category[] = [];

  constructor(
    private categoryService: CategoryService,
    private dialog: MatDialog,
    private snackBar: MatSnackBar
  ) {}

  ngOnInit(): void {
    this.loadCategories();
  }

  loadCategories(): void {
    this.categoryService.getAll({ page: 1, pageSize: 100 }).subscribe({
      next: result => {
        this.categories = result.items;
      },
      error: err => this.showError(err.message)
    });
  }

  add(): void {
    const dialogRef = this.dialog.open(CategoryDialog, {
      width: '400px'
    });

    dialogRef.afterClosed().subscribe(result => {
      if (!result) {
        return;
      }

      this.categoryService.create({
        name: result.name,
        isActive: result.isActive
      }).subscribe({
        next: () => {
          this.loadCategories();
          this.snackBar.open('Thêm danh mục thành công', 'Đóng', { duration: 2000 });
        },
        error: err => this.showError(err.message)
      });
    });
  }

  edit(category: Category): void {
    const dialogRef = this.dialog.open(CategoryDialog, {
      width: '400px',
      data: category
    });

    dialogRef.afterClosed().subscribe(result => {
      if (!result) {
        return;
      }

      this.categoryService.update(category.id, {
        name: result.name,
        isActive: result.isActive
      }).subscribe({
        next: () => {
          this.loadCategories();
          this.snackBar.open('Cập nhật danh mục thành công', 'Đóng', { duration: 2000 });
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

      this.categoryService.delete(id).subscribe({
        next: () => {
          this.loadCategories();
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
