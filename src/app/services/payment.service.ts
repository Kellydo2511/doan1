import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';

import { ApiService } from './api.service';
import {
  CreatePaymentRequest,
  Payment
} from '../interfaces/payment';

@Injectable({ providedIn: 'root' })
export class PaymentService {

  private readonly path = '/api/payments';

  constructor(private api: ApiService) {}

  pay(request: CreatePaymentRequest): Observable<Payment> {
    return this.api.post<Payment>(this.path, request);
  }

  getById(id: number): Observable<Payment> {
    return this.api.get<Payment>(`${this.path}/${id}`);
  }

  getByOrderId(orderId: number): Observable<Payment> {
    return this.api.get<Payment>(`${this.path}/by-order/${orderId}`);
  }
}
