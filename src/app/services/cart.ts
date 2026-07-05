import { Injectable, Inject, PLATFORM_ID } from '@angular/core';
import { isPlatformBrowser } from '@angular/common';
import { BehaviorSubject } from 'rxjs';

import { CartItem } from '../interfaces/cart-item';
import { Product } from '../interfaces/product';

@Injectable({ providedIn: 'root' })
export class Cart {

  private readonly TABLE_KEY = 'customer_table';
  private readonly ORDERS_KEY = 'customer_order_codes';

  private cart: CartItem[] = [];
  private tableNumber = 1;
  private notes = '';

  private cartSubject = new BehaviorSubject<CartItem[]>([]);
  cart$ = this.cartSubject.asObservable();

  constructor(@Inject(PLATFORM_ID) private platformId: Object) {
    this.tableNumber = this.readTableFromStorage();
  }

  setTable(tableNumber: number): void {
    this.tableNumber = tableNumber > 0 ? tableNumber : 1;
    this.writeTableToStorage();
  }

  getTable(): number {
    return this.tableNumber;
  }

  setNotes(notes: string): void {
    this.notes = notes;
  }

  getNotes(): string {
    return this.notes;
  }

  addToCart(product: Product): void {
    if (!product.isActive || product.stock <= 0) {
      return;
    }

    const item = this.cart.find(x => x.product.id === product.id);

    if (item) {
      if (item.quantity >= product.stock) {
        return;
      }

      item.quantity++;
    } else {
      this.cart.push({ product, quantity: 1 });
    }

    this.cartSubject.next([...this.cart]);
  }

  increase(productId: number): void {
    const item = this.cart.find(x => x.product.id === productId);

    if (!item || item.quantity >= item.product.stock) {
      return;
    }

    item.quantity++;
    this.cartSubject.next([...this.cart]);
  }

  decrease(productId: number): void {
    const item = this.cart.find(x => x.product.id === productId);

    if (!item) {
      return;
    }

    item.quantity--;

    if (item.quantity <= 0) {
      this.cart = this.cart.filter(x => x.product.id !== productId);
    }

    this.cartSubject.next([...this.cart]);
  }

  removeItem(productId: number): void {
    this.cart = this.cart.filter(x => x.product.id !== productId);
    this.cartSubject.next([...this.cart]);
  }

  clear(): void {
    this.cart = [];
    this.cartSubject.next([]);
  }

  getTotal(): number {
    return this.cart.reduce((sum, item) =>
      sum + item.product.price * item.quantity, 0);
  }

  getCart(): CartItem[] {
    return this.cart;
  }

  isEmpty(): boolean {
    return this.cart.length === 0;
  }

  rememberOrderCode(orderCode: string): void {
    if (!this.isBrowser()) {
      return;
    }

    const codes = this.getTrackedOrderCodes();

    if (!codes.includes(orderCode)) {
      codes.unshift(orderCode);
      localStorage.setItem(this.ORDERS_KEY, JSON.stringify(codes.slice(0, 20)));
    }
  }

  getTrackedOrderCodes(): string[] {
    if (!this.isBrowser()) {
      return [];
    }

    const raw = localStorage.getItem(this.ORDERS_KEY);

    if (!raw) {
      return [];
    }

    try {
      const parsed = JSON.parse(raw) as string[];
      return Array.isArray(parsed) ? parsed : [];
    } catch {
      return [];
    }
  }

  private readTableFromStorage(): number {
    if (!this.isBrowser()) {
      return 1;
    }

    const raw = localStorage.getItem(this.TABLE_KEY);
    const table = raw ? Number(raw) : 1;
    return table > 0 ? table : 1;
  }

  private writeTableToStorage(): void {
    if (!this.isBrowser()) {
      return;
    }

    localStorage.setItem(this.TABLE_KEY, String(this.tableNumber));
  }

  private isBrowser(): boolean {
    return isPlatformBrowser(this.platformId);
  }
}
