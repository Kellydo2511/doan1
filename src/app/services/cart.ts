import { Injectable } from '@angular/core';
import { BehaviorSubject } from 'rxjs';
import { cartItem } from '../interfaces/cartItem';
import { Product } from '../interfaces/product';

@Injectable({ providedIn: 'root' })
export class Cart {

  private cart: cartItem[] = [];

  private cartSubject = new BehaviorSubject<cartItem[]>([]);
  cart$ = this.cartSubject.asObservable();

  addToCart(product: Product) {

    const item = this.cart.find(x => x.product.id === product.id);

    if (item) {
      item.quantity++;
    } else {
      this.cart.push({ product, quantity: 1 });
    }

    this.cartSubject.next(this.cart);
  }
  increase(productId: number) {
    const item = this.cart.find(x => x.product.id === productId);

    if (item) {
      item.quantity++;
      this.cartSubject.next(this.cart);
    }
  }

  decrease(productId: number) {
    const item = this.cart.find(x => x.product.id === productId);

    if (!item) return;

    item.quantity--;

    if (item.quantity <= 0) {
      this.cart = this.cart.filter(x => x.product.id !== productId);
    }

    this.cartSubject.next(this.cart);
  }


  removeItem(productId: number) {
    this.cart = this.cart.filter(x => x.product.id !== productId);
    this.cartSubject.next(this.cart);
  }

  clear() {
    this.cart = [];
    this.cartSubject.next([]);
  }

  getTotal(): number {
    return this.cart.reduce((sum, i) =>
      sum + i.product.price * i.quantity, 0);
  }

  getCart() {
    return this.cart;
  }
}