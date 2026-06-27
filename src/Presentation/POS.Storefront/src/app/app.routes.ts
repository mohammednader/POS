import { Routes } from '@angular/router';

export const routes: Routes = [
  { path: '',          loadComponent: () => import('./features/home/home.component').then(m => m.HomeComponent) },
  { path: 'c/:slug',   loadComponent: () => import('./features/category/category.component').then(m => m.CategoryComponent) },
  { path: 'p/:id',     loadComponent: () => import('./features/product/product.component').then(m => m.ProductComponent) },
  { path: 'cart',      loadComponent: () => import('./features/cart/cart.component').then(m => m.CartComponent) },
  { path: 'checkout',  loadComponent: () => import('./features/checkout/checkout.component').then(m => m.CheckoutComponent) },
  { path: 'account',   loadComponent: () => import('./features/account/account.component').then(m => m.AccountComponent) },
  { path: 'search',    loadComponent: () => import('./features/search/search.component').then(m => m.SearchComponent) },
  { path: '**', redirectTo: '' }
];
