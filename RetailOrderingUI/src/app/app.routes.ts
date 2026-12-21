import { Routes } from '@angular/router';
import { AuthGuard } from './Guard/AuthGuard';
import { AdminGuard } from './Guard/AdminGuard';
import { Login } from './login/login';
import { Signup } from './signup/signup';
import { Home } from './home/home';
import { Cart } from './cart/cart';
import { OrderStatus } from './order-status/order-status';
import { Brands } from './brands/brands';
import { Categories } from './categories/categories';
import { PackagingTypes } from './packaging-types/packaging-types';
import { Products } from './products/products';
import { ProductCreate } from './product-create/product-create';
import { ProductUpdate } from './product-update/product-update';
import { Orders } from './orders/orders';

export const routes: Routes = [
  { path: '', component: Home },
  { path: 'Login', component: Login },
  { path: 'Signup', component: Signup },
  { path: 'cart', component: Cart, canActivate: [AuthGuard] },
  { path: 'orders/:id', component: OrderStatus, canActivate: [AuthGuard] },
  { path: 'admin/brands', component: Brands, canActivate: [AdminGuard] },
  { path: 'admin/categories', component: Categories, canActivate: [AdminGuard] },
  { path: 'admin/packaging', component: PackagingTypes, canActivate: [AdminGuard] },
  { path: 'admin/products', component: Products, canActivate: [AdminGuard] },
  { path: 'admin/products/create', component: ProductCreate, canActivate: [AdminGuard] },
  { path: 'admin/products/update/:id', component: ProductUpdate, canActivate: [AdminGuard] },
  { path: 'admin/orders', component: Orders, canActivate: [AdminGuard] },
  { path: '**', redirectTo: '' },
];
