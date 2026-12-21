import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { OrderResponse, PlaceOrder, UpdateOrderStatus } from '../Models/Order.model';

@Injectable({
  providedIn: 'root',
})
export class OrderServices {
  linkageurl: string = 'http://localhost:5273/api/Orders/GetAll';

  constructor(private xt: HttpClient) {}

  PlaceOrder(data: PlaceOrder): Observable<OrderResponse> {
    return this.xt.post<OrderResponse>('http://localhost:5273/api/Orders/PlaceOrder', data);
  }

  GetOrderById(id: number): Observable<OrderResponse> {
    return this.xt.get<OrderResponse>('http://localhost:5273/api/Orders/GetById/' + id);
  }

  GetAllOrders(): Observable<OrderResponse[]> {
    return this.xt.get<OrderResponse[]>(this.linkageurl);
  }

  UpdateStatus(id: number, data: UpdateOrderStatus): Observable<OrderResponse> {
    return this.xt.put<OrderResponse>('http://localhost:5273/api/Orders/UpdateStatus/' + id, data);
  }
}
