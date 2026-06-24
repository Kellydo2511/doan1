import { Component } from '@angular/core';
import { CommonModule } from '@angular/common';
import { Router } from '@angular/router';

import { FormBuilder, ReactiveFormsModule, FormGroup, Validators } from '@angular/forms';

import { MatInputModule } from '@angular/material/input';
import { MatButtonModule } from '@angular/material/button';
import { MatCardModule } from '@angular/material/card';

import { Auth } from '../../../services/auth';

@Component({
  selector: 'app-login',
  standalone: true,
  imports: [
    CommonModule,
    ReactiveFormsModule,
    MatInputModule,
    MatButtonModule,
    MatCardModule
  ],
  templateUrl: './login.html'
})
export class Login {

  form: FormGroup;
  error = '';

  constructor(
    private fb: FormBuilder,
    private auth: Auth,
    private router: Router
  ) {
    this.form = this.fb.group({
      username: ['', Validators.required],
      password: ['', Validators.required]
    });
  }

  login() {

    if (this.form.invalid) {
      this.error = 'Vui lòng nhập đầy đủ thông tin';
      return;
    }

    const { username, password } = this.form.value;

    const ok = this.auth.login(username!, password!);

    if (ok) {
      // FIX QUAN TRỌNG: tránh redirect loop
      this.router.navigate(['/admin/dashboard']);
    } else {
      this.error = 'Sai tài khoản hoặc mật khẩu';
    }
  }
}