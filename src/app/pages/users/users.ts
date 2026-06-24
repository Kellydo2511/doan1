import { Component } from '@angular/core';
import { CommonModule } from '@angular/common';

import { MatTableModule } from '@angular/material/table';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';
import { MatDialog } from '@angular/material/dialog';
import { MatSnackBar } from '@angular/material/snack-bar';
import { MatCard } from '@angular/material/card';

import { User } from '../../interfaces/users';
import { UserDialog } from './user-dialog/user-dialog';

@Component({
  selector: 'app-users',
  standalone: true,
  imports: [
    CommonModule,
    MatTableModule,
    MatButtonModule,
    MatIconModule,
    MatCard
  ],
  templateUrl: './users.html',
  styleUrl: './users.scss'
})
export class Users {

  displayedColumns = [
    'fullName',
    'username',
    'role',
    'status',
    'action'
  ];

  dataSource: User[] = [
    {
      id: 1,
      fullName: 'Admin User',
      username: 'admin',
      password: '123',
      role: 'Admin',
      status: true
    }
  ];

  constructor(
    private dialog: MatDialog,
    private snackBar: MatSnackBar
  ) {}

  add() {
    const dialogRef = this.dialog.open(UserDialog, {
      width: '500px'
    });

    dialogRef.afterClosed().subscribe(result => {
      if (!result) return;

      result.id = Date.now();

      this.dataSource = [...this.dataSource, result];

      this.snackBar.open('Thêm user thành công', 'Đóng', {
        duration: 2000
      });
    });
  }

  edit(user: User) {
    const dialogRef = this.dialog.open(UserDialog, {
      width: '500px',
      data: user
    });

    dialogRef.afterClosed().subscribe(result => {
      if (!result) return;

      this.dataSource = this.dataSource.map(u =>
        u.id === result.id ? result : u
      );
    });
  }

  delete(id: number) {
    this.dataSource = this.dataSource.filter(u => u.id !== id);

    this.snackBar.open('Xóa user thành công', 'Đóng', {
      duration: 2000
    });
  }
}