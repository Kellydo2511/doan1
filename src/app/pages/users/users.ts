import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';

import { MatTableModule } from '@angular/material/table';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';
import { MatDialog } from '@angular/material/dialog';
import { MatSnackBar } from '@angular/material/snack-bar';
import { MatCardModule } from '@angular/material/card';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import {
  MatPaginatorModule,
  PageEvent
} from '@angular/material/paginator';

import { UserManagement } from '../../interfaces/users';
import { UserDialog } from './user-dialog/user-dialog';
import { ConfirmDialog } from '../../shared/confirm-dialog/confirm-dialog';
import { UserService } from '../../services/user.service';
import { Auth } from '../../services/auth';

@Component({
  selector: 'app-users',
  standalone: true,
  imports: [
    CommonModule,
    FormsModule,
    MatTableModule,
    MatButtonModule,
    MatIconModule,
    MatCardModule,
    MatFormFieldModule,
    MatInputModule,
    MatPaginatorModule
  ],
  templateUrl: './users.html',
  styleUrl: './users.scss'
})
export class Users implements OnInit {

  displayedColumns = [
    'fullName',
    'username',
    'role',
    'status',
    'action'
  ];

  users: UserManagement[] = [];
  keyword = '';
  totalCount = 0;
  pageIndex = 0;
  pageSize = 10;

  constructor(
    private userService: UserService,
    private auth: Auth,
    private dialog: MatDialog,
    private snackBar: MatSnackBar
  ) {}

  ngOnInit(): void {
    this.loadUsers();
  }

  loadUsers(): void {
    this.userService.getAll({
      search: this.keyword.trim() || undefined,
      page: this.pageIndex + 1,
      pageSize: this.pageSize
    }).subscribe({
      next: result => {
        this.users = result.items;
        this.totalCount = result.totalCount;
      },
      error: err => this.showError(err.message)
    });
  }

  search(): void {
    this.pageIndex = 0;
    this.loadUsers();
  }

  onPageChange(event: PageEvent): void {
    this.pageIndex = event.pageIndex;
    this.pageSize = event.pageSize;
    this.loadUsers();
  }

  add(): void {
    const dialogRef = this.dialog.open(UserDialog, {
      width: '500px'
    });

    dialogRef.afterClosed().subscribe(result => {
      if (!result) {
        return;
      }

      this.userService.create(result).subscribe({
        next: () => {
          this.loadUsers();
          this.snackBar.open('Thêm nhân viên thành công', 'Đóng', { duration: 2000 });
        },
        error: err => this.showError(err.message)
      });
    });
  }

  edit(user: UserManagement): void {
    const dialogRef = this.dialog.open(UserDialog, {
      width: '500px',
      data: user
    });

    dialogRef.afterClosed().subscribe(result => {
      if (!result) {
        return;
      }

      this.userService.update(user.id, result).subscribe({
        next: () => {
          this.loadUsers();
          this.snackBar.open('Cập nhật user thành công', 'Đóng', { duration: 2000 });
        },
        error: err => this.showError(err.message)
      });
    });
  }

  toggleLock(user: UserManagement): void {
    const action = user.isActive
      ? this.userService.lock(user.id)
      : this.userService.unlock(user.id);

    action.subscribe({
      next: () => {
        this.loadUsers();
        this.snackBar.open(
          user.isActive ? 'Đã khóa tài khoản' : 'Đã mở khóa tài khoản',
          'Đóng',
          { duration: 2000 }
        );
      },
      error: err => this.showError(err.message)
    });
  }

  delete(id: number): void {
    const dialogRef = this.dialog.open(ConfirmDialog);

    dialogRef.afterClosed().subscribe(confirmed => {
      if (!confirmed) {
        return;
      }

      this.userService.delete(id).subscribe({
        next: () => {
          this.loadUsers();
          this.snackBar.open('Xóa user thành công', 'Đóng', { duration: 2000 });
        },
        error: err => this.showError(err.message)
      });
    });
  }

  isCurrentUser(user: UserManagement): boolean {
    return this.auth.getUser()?.id === user.id;
  }

  private showError(message: string): void {
    this.snackBar.open(message, 'Đóng', { duration: 3000 });
  }
}
