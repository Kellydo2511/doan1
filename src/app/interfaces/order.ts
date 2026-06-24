import { cartItem } from "./cartItem";

export interface Order {
  id: number;
  items: cartItem[];
  total: number;
  status: 'Pending' | 'Processing' | 'Done';
  createdAt: Date;
}