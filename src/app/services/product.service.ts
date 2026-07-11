import { Injectable } from '@angular/core';
import { HttpParams } from '@angular/common/http';
import { Observable } from 'rxjs';

import { ApiService } from './api.service';
import {
  CreateProductRequest,
  Product,
  ProductQuery,
  UpdateProductRequest
} from '../interfaces/product';
import { PagedResult } from '../interfaces/paged-result';

@Injectable({ providedIn: 'root' })
export class ProductService {

  private readonly path = '/api/products';

  constructor(private api: ApiService) {}

  getAll(query: ProductQuery = {}): Observable<PagedResult<Product>> {
    return this.api.get<PagedResult<Product>>(this.path, this.toParams({
      search: query.search,
      categoryId: query.categoryId,
      sortBy: query.sortBy ?? 'name',
      sortDirection: query.sortDirection ?? 'asc',
      page: query.page ?? 1,
      pageSize: query.pageSize ?? 10,
      onlyAvailable: query.onlyAvailable ? 'true' : undefined
    }));
  }

  getById(id: number): Observable<Product> {
    return this.api.get<Product>(`${this.path}/${id}`);
  }

  create(request: CreateProductRequest): Observable<Product> {
    return this.api.post<Product>(this.path, request);
  }

  update(id: number, request: UpdateProductRequest): Observable<Product> {
    return this.api.put<Product>(`${this.path}/${id}`, request);
  }

  delete(id: number): Observable<null> {
    return this.api.delete<null>(`${this.path}/${id}`);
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
