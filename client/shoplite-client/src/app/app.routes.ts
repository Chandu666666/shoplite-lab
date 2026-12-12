import { Routes } from '@angular/router';
import { OrderListComponent } from './orders/order-list.component';
import { ProductListComponent } from './products/product-list.component';

export const routes: Routes = [
  { path: '', redirectTo: 'orders', pathMatch: 'full' },
  { path: 'orders', component: OrderListComponent },
  { path: 'products', component: ProductListComponent },
];
