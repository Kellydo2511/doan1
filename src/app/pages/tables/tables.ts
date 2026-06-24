import { Component } from '@angular/core';
import { CommonModule } from '@angular/common';

import { MatCardModule }
from '@angular/material/card';

import { MatButtonModule }
from '@angular/material/button';
import { QRCodeComponent }
from 'angularx-qrcode';


@Component({
  selector: 'app-tables',
  standalone: true,
  imports: [
    CommonModule,
    MatCardModule,
    MatButtonModule
  ],
  templateUrl: './tables.html',
  styleUrl: './tables.scss'
})
export class Tables {

  tables = [

    {
      number: 1,
      status: 'Trống'
    },

    {
      number: 2,
      status: 'Đang phục vụ'
    },

    {
      number: 3,
      status: 'Trống'
    },

    {
      number: 4,
      status: 'Đang phục vụ'
    }

  ];

  getQr(table: number) {

    return `https://localhost:4200/menu?table=${table}`;

  }

}