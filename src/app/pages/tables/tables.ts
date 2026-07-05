import { Component } from '@angular/core';
import { CommonModule } from '@angular/common';
import { MatCardModule } from '@angular/material/card';
import { MatButtonModule } from '@angular/material/button';
import { QRCodeComponent } from 'angularx-qrcode';

import { environment } from '../../../environments/environment';

@Component({
  selector: 'app-tables',
  standalone: true,
  imports: [
    CommonModule,
    MatCardModule,
    MatButtonModule,
    QRCodeComponent
  ],
  templateUrl: './tables.html',
  styleUrl: './tables.scss'
})
export class Tables {

  readonly tables = Array.from({ length: 10 }, (_, index) => index + 1);

  getQrUrl(table: number): string {
    return `${environment.appUrl}/customer/menu?table=${table}`;
  }

  openMenu(table: number): void {
    window.open(this.getQrUrl(table), '_blank');
  }
}
