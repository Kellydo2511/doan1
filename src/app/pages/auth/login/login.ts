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
  submitting = false;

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
    this.error = '';
    this.submitting = true;

    this.auth.login(username!, password!).subscribe({
      next: () => {
        this.submitting = false;
        this.redirectByRole();
      },
      error: (err: Error) => {
        this.submitting = false;
        this.error = err.message || 'Sai tài khoản hoặc mật khẩu';
      }
    });
  }

  private redirectByRole(): void {
    const role = this.auth.getRole();

    if (role === 'Admin') {
      this.router.navigate(['/admin/dashboard']);
      return;
    }

    if (role === 'Staff' || role === 'Manager') {
      this.router.navigate(['/shop']);
      return;
    }

    this.router.navigate(['/no-access']);
  }
}
