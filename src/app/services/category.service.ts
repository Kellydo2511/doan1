import { Injectable } from '@angular/core';
import { HttpParams } from '@angular/common/http';
import { Observable } from 'rxjs';

import { ApiService } from './api.service';
import {
  Category,
  CategoryQuery,
  CreateCategoryRequest,
  UpdateCategoryRequest
} from '../interfaces/category';
import { PagedResult } from '../interfaces/paged-result';

@Injectable({ providedIn: 'root' })
export class CategoryService {

  private readonly path = '/api/categories';

  constructor(private api: ApiService) {}

  getAll(query: CategoryQuery = {}): Observable<PagedResult<Category>> {
    return this.api.get<PagedResult<Category>>(this.path, this.toParams({
      search: query.search,
      page: query.page ?? 1,
      pageSize: query.pageSize ?? 100
    }));
  }

  getById(id: number): Observable<Category> {
    return this.api.get<Category>(`${this.path}/${id}`);
  }

  create(request: CreateCategoryRequest): Observable<Category> {
    return this.api.post<Category>(this.path, request);
  }

  update(id: number, request: UpdateCategoryRequest): Observable<Category> {
    return this.api.put<Category>(`${this.path}/${id}`, request);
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
