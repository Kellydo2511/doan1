import { Injectable } from '@angular/core';
import { HttpParams } from '@angular/common/http';
import { Observable } from 'rxjs';

import { ApiService } from './api.service';
import { PagedResult } from '../interfaces/paged-result';
import {
  RegisterUserRequest,
  UpdateUserRequest,
  UserManagement,
  UserQuery
} from '../interfaces/users';

@Injectable({ providedIn: 'root' })
export class UserService {

  private readonly path = '/api/users';

  constructor(private api: ApiService) {}

  getAll(query: UserQuery = {}): Observable<PagedResult<UserManagement>> {
    return this.api.get<PagedResult<UserManagement>>(this.path, this.toParams({
      search: query.search,
      page: query.page ?? 1,
      pageSize: query.pageSize ?? 10
    }));
  }

  getById(id: number): Observable<UserManagement> {
    return this.api.get<UserManagement>(`${this.path}/${id}`);
  }

  create(request: RegisterUserRequest): Observable<unknown> {
    return this.api.post<unknown>('/api/auth/register', request);
  }

  update(id: number, request: UpdateUserRequest): Observable<UserManagement> {
    return this.api.put<UserManagement>(`${this.path}/${id}`, request);
  }

  delete(id: number): Observable<null> {
    return this.api.delete<null>(`${this.path}/${id}`);
  }

  lock(id: number): Observable<null> {
    return this.api.put<null>(`${this.path}/${id}/lock`, {});
  }

  unlock(id: number): Observable<null> {
    return this.api.put<null>(`${this.path}/${id}/unlock`, {});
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
