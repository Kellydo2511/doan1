export interface Category {
  id: number;
  name: string;
  isActive: boolean;
  createdAt?: string;
  updatedAt?: string;
}

export interface CreateCategoryRequest {
  name: string;
  isActive: boolean;
}

export interface UpdateCategoryRequest {
  name: string;
  isActive: boolean;
}

export interface CategoryQuery {
  search?: string;
  page?: number;
  pageSize?: number;
}
