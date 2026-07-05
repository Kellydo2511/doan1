export interface OrderDetail {
  id: number;
  productId: number;
  productName: string;
  quantity: number;
  unitPrice: number;
  subTotal: number;
}

export interface Order {
  id: number;
  orderCode: string;
  tableNumber?: number | null;
  userId?: number | null;
  userFullName?: string | null;
  totalAmount: number;
  status: string;
  notes?: string | null;
  createdAt: string;
  updatedAt?: string | null;
  items: OrderDetail[];
}

export interface CreateOrderItemRequest {
  productId: number;
  quantity: number;
}

export interface CreateOrderRequest {
  tableNumber?: number | null;
  notes?: string | null;
  items: CreateOrderItemRequest[];
}

export interface CreateCustomerOrderRequest {
  tableNumber: number;
  notes?: string | null;
  items: CreateOrderItemRequest[];
}

export interface OrderQuery {
  search?: string;
  status?: string;
  page?: number;
  pageSize?: number;
}
