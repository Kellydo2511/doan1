export interface Product {
  id: number;
  name: string;
  categoryId: number;
  categoryName: string;
  price: number;
  quantity: number;
  description: string;
  image: string;
  status: boolean;
  createdAt?: Date;
  updatedAt?: Date;
}
