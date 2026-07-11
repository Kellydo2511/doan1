import { Injectable } from '@angular/core';
import { HttpParams } from '@angular/common/http';
import { Observable } from 'rxjs';

import { ApiService } from './api.service';
import {
  CreateOrderRequest,
  Order,
  OrderQuery
} from '../interfaces/order';
import { PagedResult } from '../interfaces/paged-result';

@Injectable({ providedIn: 'root' })
export class OrderService {

  private readonly path = '/api/orders';

  constructor(private api: ApiService) {}

  create(request: CreateOrderRequest): Observable<Order> {
    return this.api.post<Order>(this.path, request);
  }

  getAll(query: OrderQuery = {}): Observable<PagedResult<Order>> {
    return this.api.get<PagedResult<Order>>(this.path, this.toParams({
      search: query.search,
      status: query.status,
      page: query.page ?? 1,
      pageSize: query.pageSize ?? 10
    }));
  }

  getById(id: number): Observable<Order> {
    return this.api.get<Order>(`${this.path}/${id}`);
  }

  getPendingByTable(tableNumber: number): Observable<Order | null> {
    return this.api.get<Order | null>(`${this.path}/pending/table/${tableNumber}`);
  }

  private toParams(values: Record<string, string | number | undefined>): HttpParams {
    let params = new HttpParams();

    for (const [key, value] of Object.entries(values)) {
      if (value !== undefined && value !== '') {
        params = params.set(key, String(value));
      }
    }

    return params;
  }
}
