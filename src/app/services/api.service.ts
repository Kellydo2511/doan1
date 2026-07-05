import { Injectable } from '@angular/core';
import { HttpClient, HttpErrorResponse, HttpParams } from '@angular/common/http';
import { Observable, throwError } from 'rxjs';
import { catchError, finalize, map } from 'rxjs/operators';

import { environment } from '../../environments/environment';
import { ApiResponse } from '../interfaces/api-response';
import { LoadingService } from './loading.service';

@Injectable({ providedIn: 'root' })
export class ApiService {

  private readonly baseUrl = environment.apiUrl;

  constructor(
    private http: HttpClient,
    private loading: LoadingService
  ) {}

  get<T>(path: string, params?: HttpParams): Observable<T> {
    return this.request(
      this.http.get<ApiResponse<T>>(`${this.baseUrl}${path}`, { params })
    );
  }

  post<T>(path: string, body: unknown): Observable<T> {
    return this.request(
      this.http.post<ApiResponse<T>>(`${this.baseUrl}${path}`, body)
    );
  }

  put<T>(path: string, body: unknown): Observable<T> {
    return this.request(
      this.http.put<ApiResponse<T>>(`${this.baseUrl}${path}`, body)
    );
  }

  delete<T>(path: string): Observable<T> {
    return this.request(
      this.http.delete<ApiResponse<T>>(`${this.baseUrl}${path}`)
    );
  }

  private request<T>(observable: Observable<ApiResponse<T>>): Observable<T> {
    this.loading.show();

    return observable.pipe(
      finalize(() => this.loading.hide()),
      map(response => {
        if (!response.success) {
          throw new Error(response.message || 'Request failed.');
        }

        return response.data;
      }),
      catchError(error => throwError(() => new Error(this.extractErrorMessage(error))))
    );
  }

  extractErrorMessage(error: unknown): string {
    if (error instanceof HttpErrorResponse) {
      const body = error.error as ApiResponse<unknown> | undefined;
      if (body?.message) {
        return body.message;
      }

      if (error.status === 0) {
        return 'Không thể kết nối tới server. Vui lòng kiểm tra API đang chạy.';
      }
    }

    if (error instanceof Error && error.message) {
      return error.message;
    }

    return 'Đã xảy ra lỗi không mong muốn.';
  }
}
