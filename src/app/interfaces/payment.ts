export type PaymentMethod = 'Cash' | 'BankTransfer';

export interface Payment {
  id: number;
  orderId: number;
  orderCode: string;
  amount: number;
  paymentDate: string;
  method: string;
  status: string;
  createdAt: string;
}

export interface CreatePaymentRequest {
  orderId: number;
  paymentMethod: PaymentMethod;
}
