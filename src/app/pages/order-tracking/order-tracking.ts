import { Component } from '@angular/core';
import { CommonModule } from '@angular/common';
import { MatCardModule }
from '@angular/material/card';

@Component({
  selector: 'app-order-tracking',
  imports: [
    CommonModule,
    MatCardModule
  ],
  templateUrl: './order-tracking.html',
  styleUrl: './order-tracking.scss',
})
export class OrderTracking {
  status =
    'Đang pha chế';
}
