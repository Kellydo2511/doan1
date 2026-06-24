export interface User {
  id: number;
  fullName: string;
  username: string;
  password: string;
  role: 'Admin' | 'Manager' | 'Staff';
  status: boolean;
}