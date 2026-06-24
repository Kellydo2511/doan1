import { Component } from '@angular/core';
import { CommonModule } from '@angular/common';

import { MatCardModule }
from '@angular/material/card';

import { MatTableModule }
from '@angular/material/table';

@Component({
selector:'app-orders',
standalone:true,
imports:[
CommonModule,
MatCardModule,
MatTableModule
],
templateUrl:'./orders.html',
styleUrl:'./orders.scss'
})
export class Orders{

displayedColumns=[
'id',
'table',
'total',
'status'
];

orders=[

{
id:1,
table:5,
total:120000,
status:'Đang pha chế'
},

{
id:2,
table:2,
total:240000,
status:'Hoàn thành'
}

];

}