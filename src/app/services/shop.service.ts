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

type CartKey = string;

@Injectable({ providedIn: 'root' })
export class ShopService {

  readonly tableCount = 10;

  private readonly isTakeAwaySubject = new BehaviorSubject<boolean>(false);
  private readonly selectedTableSubject = new BehaviorSubject<number>(1);
  private readonly cartSubject = new BehaviorSubject<PosCartItem[]>([]);
  private readonly notesSubject = new BehaviorSubject<string>('');
  private readonly currentOrderSubject = new BehaviorSubject<Order | null>(null);

  private readonly carts = new Map<CartKey, PosCartItem[]>();
  private readonly notesMap = new Map<CartKey, string>();
  private readonly ordersMap = new Map<CartKey, Order | null>();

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
    this.syncActiveState();
  }

  selectTable(tableNumber: number): void {
    this.isTakeAwaySubject.next(false);
    this.selectedTableSubject.next(tableNumber);
    this.syncActiveState();
  }

  setNotes(notes: string): void {
    const key = this.cartKey();
    this.notesMap.set(key, notes);
    this.notesSubject.next(notes);
  }

  addToCart(product: Product): void {
    if (!product.isActive || product.stock <= 0) {
      return;
    }

    const cart = [...this.getActiveCart()];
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

    this.setActiveCart(cart);
    this.clearActiveOrder();
  }

  removeFromCart(productId: number): void {
    const cart = this.getActiveCart().filter(item => item.productId !== productId);
    this.setActiveCart(cart);
    this.clearActiveOrder();
  }

  updateQuantity(productId: number, quantity: number): void {
    if (quantity <= 0) {
      this.removeFromCart(productId);
      return;
    }

    const cart = this.getActiveCart().map(item => {
      if (item.productId !== productId) {
        return item;
      }

      return {
        ...item,
        quantity: Math.min(quantity, item.stock)
      };
    });

    this.setActiveCart(cart);
    this.clearActiveOrder();
  }

  getCartTotal(): number {
    return this.cartSubject.value.reduce(
      (total, item) => total + item.price * item.quantity,
      0
    );
  }

  clearCart(): void {
    this.setActiveCart([]);
  }

  setCurrentOrder(order: Order | null): void {
    const key = this.cartKey();
    this.ordersMap.set(key, order);
    this.currentOrderSubject.next(order);
  }

  resetAfterPayment(): void {
    const key = this.cartKey();
    this.carts.set(key, []);
    this.notesMap.set(key, '');
    this.ordersMap.set(key, null);
    this.syncActiveState();
  }

  canModifyCart(): boolean {
    const order = this.currentOrderSubject.value;
    return !order || order.status === 'Pending';
  }

  private cartKey(): CartKey {
    return this.isTakeAwaySubject.value
      ? 'takeaway'
      : `table-${this.selectedTableSubject.value}`;
  }

  private getActiveCart(): PosCartItem[] {
    const key = this.cartKey();

    if (!this.carts.has(key)) {
      this.carts.set(key, []);
    }

    return this.carts.get(key)!;
  }

  private setActiveCart(cart: PosCartItem[]): void {
    const key = this.cartKey();
    this.carts.set(key, cart);
    this.cartSubject.next([...cart]);
  }

  private clearActiveOrder(): void {
    const key = this.cartKey();
    this.ordersMap.set(key, null);
    this.currentOrderSubject.next(null);
  }

  private syncActiveState(): void {
    const key = this.cartKey();
    this.cartSubject.next([...(this.carts.get(key) ?? [])]);
    this.notesSubject.next(this.notesMap.get(key) ?? '');
    this.currentOrderSubject.next(this.ordersMap.get(key) ?? null);
  }
}
