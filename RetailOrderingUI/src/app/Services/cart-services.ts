import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { AddToCart, CartItem, UpdateCartQty } from '../Models/Cart.model';

@Injectable({
  providedIn: 'root',
})
export class CartServices {
  linkageurl: string = 'http://localhost:5273/api/Cart/GetMyCart';

  constructor(private xt: HttpClient) {}

  GetMyCart(): Observable<CartItem[]> {
    return this.xt.get<CartItem[]>(this.linkageurl);
  }

  AddItem(data: AddToCart): Observable<CartItem> {
    return this.xt.post<CartItem>('http://localhost:5273/api/Cart/AddItem', data);
  }

  UpdateQty(id: number, data: UpdateCartQty): Observable<CartItem> {
    return this.xt.put<CartItem>('http://localhost:5273/api/Cart/UpdateQty/' + id, data);
  }

  RemoveItem(id: number): Observable<string> {
    return this.xt.delete('http://localhost:5273/api/Cart/RemoveItem/' + id, {
      responseType: 'text',
    });
  }

  ClearCart(): Observable<string> {
    return this.xt.delete('http://localhost:5273/api/Cart/Clear', {
      responseType: 'text',
    });
  }
}
