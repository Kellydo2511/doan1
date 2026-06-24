import { Component, Inject } from '@angular/core';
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
    MatFormFieldModule
  ],
  templateUrl: './product-dialog.html',
  styleUrl: './product-dialog.scss'
})
export class ProductDialog {

  form: FormGroup;

  previewImage: string = '';

  // ✔️ categories chuẩn (id + name)
  categories = [
    { id: 1, name: 'Cà phê' },
    { id: 2, name: 'Trà' },
    { id: 3, name: 'Đá xay' },
    { id: 4, name: 'Nước ép' }
  ];

  constructor(
    private fb: FormBuilder,
    private dialogRef: MatDialogRef<ProductDialog>,
    @Inject(MAT_DIALOG_DATA) public data: any
  ) {

    // ✔️ FORM CHUẨN
    this.form = this.fb.group({

      id: [0],

      name: ['', Validators.required],

      categoryId: [null, Validators.required], // ✅ FIX

      price: [
        0,
        [Validators.required, Validators.min(1000)]
      ],

      quantity: [0, Validators.required],

      description: [''],

      image: [''],

      status: [true]

    });

    // ✔️ PATCH DATA khi EDIT
    if (data) {
      this.form.patchValue({
        ...data,
        categoryId: data.categoryId
      });

      this.previewImage = data.image;
    }
  }

  // ✔️ upload ảnh
  onFileChange(event: Event) {

    const input = event.target as HTMLInputElement;

    if (!input.files || input.files.length === 0) {
      return;
    }

    const file = input.files[0];

    const reader = new FileReader();

    reader.onload = () => {

      this.previewImage = reader.result as string;

      this.form.patchValue({
        image: this.previewImage
      });

    };

    reader.readAsDataURL(file);
  }

  // ✔️ save dialog
  save() {

    if (this.form.invalid) {
      return;
    }

    this.dialogRef.close(this.form.value);
  }
}