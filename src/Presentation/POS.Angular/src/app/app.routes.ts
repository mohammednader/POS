import { Routes } from '@angular/router';
import { authGuard, guestGuard, roleGuard } from './core/guards/auth.guard';

export const routes: Routes = [
  { path: '', redirectTo: 'dashboard', pathMatch: 'full' },

  {
    path: 'auth',
    canActivate: [guestGuard],
    loadComponent: () => import('./features/auth/auth-layout.component').then(m => m.AuthLayoutComponent),
    children: [
      { path: '', redirectTo: 'login', pathMatch: 'full' },
      { path: 'login',    loadComponent: () => import('./features/auth/login.component').then(m => m.LoginComponent) },
      { path: 'register', loadComponent: () => import('./features/auth/register.component').then(m => m.RegisterComponent) }
    ]
  },

  {
    path: '',
    canActivate: [authGuard],
    loadComponent: () => import('./layout/main-layout.component').then(m => m.MainLayoutComponent),
    children: [
      { path: 'dashboard',       loadComponent: () => import('./features/dashboard/dashboard.component').then(m => m.DashboardComponent) },
      { path: 'sales',           loadComponent: () => import('./features/sales/sales.component').then(m => m.SalesComponent) },
      { path: 'products',        loadComponent: () => import('./features/products/products.component').then(m => m.ProductsComponent) },
      { path: 'purchases',       loadComponent: () => import('./features/purchases/purchases.component').then(m => m.PurchasesComponent) },
      { path: 'inventory',       loadComponent: () => import('./features/inventory/inventory.component').then(m => m.InventoryComponent) },
      { path: 'invoices',        loadComponent: () => import('./features/invoices/invoices.component').then(m => m.InvoicesComponent) },
      { path: 'expenses',        loadComponent: () => import('./features/expenses/expenses.component').then(m => m.ExpensesComponent) },
      { path: 'payment-orders',  loadComponent: () => import('./features/payment-orders/payment-orders.component').then(m => m.PaymentOrdersComponent) },
      { path: 'receipt-orders',  loadComponent: () => import('./features/receipt-orders/receipt-orders.component').then(m => m.ReceiptOrdersComponent) },
      { path: 'reports',         loadComponent: () => import('./features/reports/reports.component').then(m => m.ReportsComponent) },
      { path: 'customers',       loadComponent: () => import('./features/customers/customers.component').then(m => m.CustomersComponent) },
      { path: 'suppliers',       loadComponent: () => import('./features/suppliers/suppliers.component').then(m => m.SuppliersComponent) },
      { path: 'warehouses',      loadComponent: () => import('./features/warehouses/warehouses.component').then(m => m.WarehousesComponent) },
      { path: 'qr-receiving',    loadComponent: () => import('./features/qr-receiving/qr-receiving.component').then(m => m.QrReceivingComponent) },
      { path: 'audit',           loadComponent: () => import('./features/audit/audit.component').then(m => m.AuditComponent) },
      {
        path: 'users',
        canActivate: [roleGuard('Administrator')],
        loadComponent: () => import('./features/users/users.component').then(m => m.UsersComponent)
      },
      {
        path: 'users/:id',
        canActivate: [roleGuard('Administrator')],
        loadComponent: () => import('./features/users/user-edit.component').then(m => m.UserEditComponent)
      },
      {
        path: 'roles',
        canActivate: [roleGuard('Administrator')],
        loadComponent: () => import('./features/roles/roles.component').then(m => m.RolesComponent)
      }
    ]
  },

  { path: '**', redirectTo: 'dashboard' }
];
