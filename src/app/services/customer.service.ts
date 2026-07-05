import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';

import { ApiService } from './api.service';
import { Product } from '../interfaces/product';
import { CreateCustomerOrderRequest, Order } from '../interfaces/order';

@Injectable({ providedIn: 'root' })
export class CustomerService {

  private readonly path = '/api/customer';

  constructor(private api: ApiService) {}

  getMenu(): Observable<Product[]> {
    return this.api.get<Product[]>(`${this.path}/menu`);
  }

  placeOrder(request: CreateCustomerOrderRequest): Observable<Order> {
    return this.api.post<Order>(`${this.path}/orders`, request);
  }

  trackOrder(orderCode: string): Observable<Order> {
    return this.api.get<Order>(`${this.path}/orders/${encodeURIComponent(orderCode)}`);
  }
}
