import { Component, Inject, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';

import {
  FormBuilder,
  FormGroup,
  ReactiveFormsModule,
  Validators
} from '@angular/forms';

import {
  MAT_DIALOG_DATA,
  MatDialogRef,
  MatDialogModule
} from '@angular/material/dialog';

import { MatInputModule } from '@angular/material/input';
import { MatButtonModule } from '@angular/material/button';
import { MatSelectModule } from '@angular/material/select';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatSlideToggleModule } from '@angular/material/slide-toggle';
import {
  MatSnackBar,
  MatSnackBarModule
} from '@angular/material/snack-bar';

import { CategoryService } from '../../../services/category.service';
import { Category } from '../../../interfaces/category';
import { Product } from '../../../interfaces/product';

@Component({
  selector: 'app-product-dialog',
  standalone: true,
  imports: [
    CommonModule,
    ReactiveFormsModule,
    MatDialogModule,
    MatInputModule,
    MatButtonModule,
    MatSelectModule,
    MatFormFieldModule,
    MatSlideToggleModule,
    MatSnackBarModule
  ],
  templateUrl: './product-dialog.html',
  styleUrl: './product-dialog.scss'
})
export class ProductDialog implements OnInit {

  private static readonly MaxImageSizeBytes = 1 * 1024 * 1024;

  form: FormGroup;
  previewImage = '';
  categories: Category[] = [];

  constructor(
    private fb: FormBuilder,
    private categoryService: CategoryService,
    private snackBar: MatSnackBar,
    private dialogRef: MatDialogRef<ProductDialog>,
    @Inject(MAT_DIALOG_DATA) public data: Product | null
  ) {
    this.form = this.fb.group({
      name: ['', Validators.required],
      categoryId: [null, Validators.required],
      price: [0, [Validators.required, Validators.min(1000)]],
      stock: [0, [Validators.required, Validators.min(0)]],
      description: [''],
      imageUrl: [''],
      isActive: [true]
    });

    if (data) {
      this.form.patchValue({
        name: data.name,
        categoryId: data.categoryId,
        price: data.price,
        stock: data.stock,
        description: data.description ?? '',
        imageUrl: data.imageUrl ?? '',
        isActive: data.isActive
      });

      this.previewImage = data.imageUrl ?? '';
    }
  }

  ngOnInit(): void {
    this.categoryService.getAll({ page: 1, pageSize: 100 }).subscribe({
      next: result => {
        this.categories = result.items.filter(c => c.isActive);
      },
      error: () => {
        this.snackBar.open('Không thể tải danh mục. Kiểm tra API đang chạy.', 'Đóng', { duration: 3000 });
      }
    });
  }

  onFileChange(event: Event): void {
    const input = event.target as HTMLInputElement;

    if (!input.files?.length) {
      return;
    }

    const file = input.files[0];

    if (file.size > ProductDialog.MaxImageSizeBytes) {
      this.snackBar.open('Ảnh không được vượt quá 1MB', 'Đóng', { duration: 3000 });
      input.value = '';
      return;
    }

    const reader = new FileReader();

    reader.onload = () => {
      this.previewImage = reader.result as string;
      this.form.patchValue({ imageUrl: this.previewImage });
    };

    reader.readAsDataURL(file);
  }

  save(): void {
    if (this.form.invalid) {
      return;
    }

    this.dialogRef.close(this.form.value);
  }
}
