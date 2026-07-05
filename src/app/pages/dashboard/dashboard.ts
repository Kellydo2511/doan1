import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { MatCardModule } from '@angular/material/card';
import { MatTableModule } from '@angular/material/table';
import { MatSnackBar, MatSnackBarModule } from '@angular/material/snack-bar';
import { BaseChartDirective } from 'ng2-charts';
import { ChartConfiguration } from 'chart.js';

import { DashboardService } from '../../services/dashboard.service';
import { Dashboard, TopProduct } from '../../interfaces/dashboard';

@Component({
  selector: 'app-dashboard',
  standalone: true,
  imports: [
    CommonModule,
    MatCardModule,
    MatTableModule,
    MatSnackBarModule,
    BaseChartDirective
  ],
  templateUrl: './dashboard.html',
  styleUrl: './dashboard.scss'
})
export class dashboard implements OnInit {

  totalRevenue = 0;
  todayRevenue = 0;
  totalOrders = 0;
  paidOrders = 0;
  pendingOrders = 0;
  cancelledOrders = 0;
  topProducts: TopProduct[] = [];

  topProductColumns = ['productName', 'totalQuantitySold', 'totalRevenue'];

  barChartData: ChartConfiguration<'bar'>['data'] = {
    labels: [],
    datasets: [{
      label: 'Doanh thu',
      data: []
    }]
  };

  constructor(
    private dashboardService: DashboardService,
    private snackBar: MatSnackBar
  ) {}

  ngOnInit(): void {
    this.loadDashboard();
  }

  loadDashboard(): void {
    this.dashboardService.getDashboard().subscribe({
      next: data => this.applyDashboard(data),
      error: err => {
        this.snackBar.open(err.message, 'Đóng', { duration: 3000 });
      }
    });
  }

  private applyDashboard(data: Dashboard): void {
    this.totalRevenue = data.totalRevenue;
    this.todayRevenue = data.todayRevenue;
    this.totalOrders = data.totalOrders;
    this.paidOrders = data.paidOrders;
    this.pendingOrders = data.pendingOrders;
    this.cancelledOrders = data.cancelledOrders;
    this.topProducts = data.top5Products ?? [];

    this.barChartData = {
      labels: (data.revenueByMonth ?? []).map(item => item.monthLabel),
      datasets: [{
        label: 'Doanh thu',
        data: (data.revenueByMonth ?? []).map(item => item.revenue)
      }]
    };
  }
}
