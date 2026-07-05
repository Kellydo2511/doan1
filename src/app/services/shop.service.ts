import { Injectable } from '@angular/core';
import { BehaviorSubject } from 'rxjs';

import { Product } from '../interfaces/product';
import { Order } from '../interfaces/order';

export interface PosCartItem {
  productId: number;
  name: string;
  price: number;
  quantity: number;
  stock: number;
}

@Injectable({ providedIn: 'root' })
export class ShopService {

  readonly tableCount = 10;

  private readonly isTakeAwaySubject = new BehaviorSubject<boolean>(false);
  private readonly selectedTableSubject = new BehaviorSubject<number>(1);
  private readonly cartSubject = new BehaviorSubject<PosCartItem[]>([]);
  private readonly notesSubject = new BehaviorSubject<string>('');
  private readonly currentOrderSubject = new BehaviorSubject<Order | null>(null);

  readonly isTakeAway$ = this.isTakeAwaySubject.asObservable();
  readonly selectedTable$ = this.selectedTableSubject.asObservable();
  readonly cart$ = this.cartSubject.asObservable();
  readonly notes$ = this.notesSubject.asObservable();
  readonly currentOrder$ = this.currentOrderSubject.asObservable();

  get tables(): number[] {
    return Array.from({ length: this.tableCount }, (_, index) => index + 1);
  }

  get isTakeAway(): boolean {
    return this.isTakeAwaySubject.value;
  }

  get selectedTable(): number {
    return this.selectedTableSubject.value;
  }

  get cart(): PosCartItem[] {
    return this.cartSubject.value;
  }

  get notes(): string {
    return this.notesSubject.value;
  }

  get currentOrder(): Order | null {
    return this.currentOrderSubject.value;
  }

  selectTakeAway(): void {
    this.isTakeAwaySubject.next(true);
    this.currentOrderSubject.next(null);
  }

  selectTable(tableNumber: number): void {
    this.isTakeAwaySubject.next(false);
    this.selectedTableSubject.next(tableNumber);
    this.currentOrderSubject.next(null);
  }

  setNotes(notes: string): void {
    this.notesSubject.next(notes);
  }

  addToCart(product: Product): void {
    if (!product.isActive || product.stock <= 0) {
      return;
    }

    const cart = [...this.cartSubject.value];
    const existing = cart.find(item => item.productId === product.id);

    if (existing) {
      if (existing.quantity >= product.stock) {
        return;
      }

      existing.quantity += 1;
    } else {
      cart.push({
        productId: product.id,
        name: product.name,
        price: product.price,
        quantity: 1,
        stock: product.stock
      });
    }

    this.cartSubject.next(cart);
    this.currentOrderSubject.next(null);
  }

  removeFromCart(productId: number): void {
    this.cartSubject.next(
      this.cartSubject.value.filter(item => item.productId !== productId)
    );
    this.currentOrderSubject.next(null);
  }

  updateQuantity(productId: number, quantity: number): void {
    if (quantity <= 0) {
      this.removeFromCart(productId);
      return;
    }

    const cart = this.cartSubject.value.map(item => {
      if (item.productId !== productId) {
        return item;
      }

      return {
        ...item,
        quantity: Math.min(quantity, item.stock)
      };
    });

    this.cartSubject.next(cart);
    this.currentOrderSubject.next(null);
  }

  getCartTotal(): number {
    return this.cartSubject.value.reduce(
      (total, item) => total + item.price * item.quantity,
      0
    );
  }

  clearCart(): void {
    this.cartSubject.next([]);
  }

  setCurrentOrder(order: Order | null): void {
    this.currentOrderSubject.next(order);
  }

  resetAfterPayment(): void {
    this.clearCart();
    this.notesSubject.next('');
    this.currentOrderSubject.next(null);
  }

  canModifyCart(): boolean {
    const order = this.currentOrderSubject.value;
    return !order || order.status === 'Pending';
  }
}
