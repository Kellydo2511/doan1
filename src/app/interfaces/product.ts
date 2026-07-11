export interface Product {
  id: number;
  name: string;
  categoryId: number;
  categoryName: string;
  price: number;
  stock: number;
  description?: string;
  imageUrl?: string;
  hasImage?: boolean;
  isActive: boolean;
  createdAt?: string;
  updatedAt?: string;
}

export interface CreateProductRequest {
  name: string;
  price: number;
  description?: string;
  imageUrl?: string;
  stock: number;
  categoryId: number;
  isActive: boolean;
}

export interface UpdateProductRequest {
  name: string;
  price: number;
  description?: string;
  imageUrl?: string;
  stock: number;
  categoryId: number;
  isActive: boolean;
}

export interface ProductQuery {
  search?: string;
  categoryId?: number;
  sortBy?: string;
  sortDirection?: string;
  page?: number;
  pageSize?: number;
  onlyAvailable?: boolean;
}
