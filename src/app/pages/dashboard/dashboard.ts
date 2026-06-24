import { Component } from '@angular/core';
import { CommonModule } from '@angular/common';
import { MatCardModule } from '@angular/material/card';
import { BaseChartDirective } from 'ng2-charts';
import { ChartConfiguration } from 'chart.js';

@Component({
  selector: 'app-dashboard',
  standalone: true,
  imports: [CommonModule, MatCardModule, BaseChartDirective],
  templateUrl: './dashboard.html',
  styleUrl: './dashboard.scss'
})
export class dashboard {

  revenue = 5200000;
  orders = 120;
  products = 55;
  tables = 18;

  barChartData:
ChartConfiguration<'bar'>['data']
=
{

labels:[
'T2',
'T3',
'T4',
'T5',
'T6',
'T7',
'CN'
],

datasets:[

{

label:
'Doanh thu',

data:[
3000000,
4000000,
5000000,
7000000,
9000000,
11000000,
8000000
]

}

]

};

}