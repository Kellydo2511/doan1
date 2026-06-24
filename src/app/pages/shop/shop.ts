import { Component } from '@angular/core';
import { OrderItemComponent } from './order-item/order-item';
import { ContentComponent } from "./content/content";
import { HoadonComponent } from "./hoadon/hoadon";
import { BanComponent } from "./ban/ban";
import { HdbhComponent } from "./hdbh/hdbh";
import { RouterLink, RouterLinkActive } from '@angular/router';

@Component({
    selector: 'app-sale',
    standalone: true,
    templateUrl: './shop.html',
    styleUrl: './shop.scss',
    imports: [RouterLink, RouterLinkActive, OrderItemComponent, ContentComponent, HoadonComponent, BanComponent, HdbhComponent]
})
export class Shop {

}
