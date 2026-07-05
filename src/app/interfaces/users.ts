export interface UserManagement {
  id: number;
  fullName: string;
  username: string;
  roleId: number;
  role: string;
  isActive: boolean;
  createdAt?: string;
  updatedAt?: string;
}

export interface UpdateUserRequest {
  fullName: string;
  username: string;
  roleId: number;
}

export interface RegisterUserRequest {
  fullName: string;
  username: string;
  password: string;
  confirmPassword: string;
}

export interface UserQuery {
  search?: string;
  page?: number;
  pageSize?: number;
}

export interface RoleOption {
  id: number;
  name: string;
}

export const ROLE_OPTIONS: RoleOption[] = [
  { id: 1, name: 'Admin' },
  { id: 2, name: 'Staff' }
];
