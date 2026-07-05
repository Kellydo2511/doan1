import { Routes } from '@angular/router';
import { AuthGuard } from './services/auth-guard';

export const routes: Routes = [

  // =====================
  // PUBLIC QR CUSTOMER
  // =====================
  {
    path: 'customer',
    loadComponent: () =>
      import('./layouts/customer-layout/customer-layout')
        .then(m => m.CustomerLayout),

    children: [

      {
        path: 'menu',
        loadComponent: () =>
          import('./pages/customer-menu/customer-menu')
            .then(m => m.CustomerMenu)
      },

      {
        path: 'cart',
        loadComponent: () =>
          import('./pages/cart/cart')
            .then(m => m.CustomerCart)
      },

      {
        path: 'orders',
        loadComponent: () =>
          import('./pages/order-tracking/order-tracking')
            .then(m => m.OrderTracking)
      },

      {
        path: '',
        redirectTo: 'menu',
        pathMatch: 'full'
      }
    ]
  },

  // =====================
  // AUTH
  // =====================
  {
    path: 'login',
    loadComponent: () =>
      import('./pages/auth/login/login')
        .then(m => m.Login)
  },

  {
    path: 'no-access',
    loadComponent: () =>
      import('./shared/no-access/no-access')
        .then(m => m.NoAccess)
  },

  // =====================
  // STAFF + ADMIN SHOP (BÁN HÀNG)
  // =====================
  {
    path: 'shop',
    loadComponent: () =>
      import('./pages/shop/shop')
        .then(m => m.Shop),
    canActivate: [AuthGuard],
    data: { roles: ['Staff', 'Admin'] }
  },

  // =====================
  // ADMIN SYSTEM
  // =====================
  {
    path: 'admin',
    loadComponent: () =>
      import('./layouts/admin-layout/admin-layout')
        .then(m => m.AdminLayout),
    canActivate: [AuthGuard],
    data: { roles: ['Admin'] },

    children: [
      {
        path: 'dashboard',
        loadComponent: () =>
          import('./pages/dashboard/dashboard')
            .then(m => m.dashboard)
      },
      {
        path: 'products',
        loadComponent: () =>
          import('./pages/products/products')
            .then(m => m.Products)
      },
      {
        path: 'categories',
        loadComponent: () =>
          import('./pages/categories/categories')
            .then(m => m.Categories)
      },
      {
        path: 'orders',
        loadComponent: () =>
          import('./pages/orders/orders')
            .then(m => m.Orders)
      },
      {
        path: 'tables',
        loadComponent: () =>
          import('./pages/tables/tables')
            .then(m => m.Tables)
      },
      {
        path: 'shop',
        loadComponent: () =>
          import('./pages/shop/shop')
            .then(m => m.Shop)
      },
      {
        path: 'users',
        loadComponent: () =>
          import('./pages/users/users')
            .then(m => m.Users)
      }
    ]
  },

  // =====================
  // FALLBACK
  // =====================
  {
    path: '**',
    redirectTo: 'menu'
  }
];