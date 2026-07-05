export interface AuthToken {
  token: string;
  expiresAt: string;
}

export interface AuthUser {
  id: number;
  fullName: string;
  username: string;
  role: string;
  isActive: boolean;
  createdAt: string;
}

export interface AuthResponse {
  auth: AuthToken;
  user: AuthUser;
}

export interface LoginRequest {
  username: string;
  password: string;
}

export interface ChangePasswordRequest {
  currentPassword: string;
  newPassword: string;
  confirmNewPassword: string;
}
