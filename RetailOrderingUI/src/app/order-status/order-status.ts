import { DatePipe } from '@angular/common';
import { ChangeDetectorRef, Component } from '@angular/core';
import { ActivatedRoute, RouterLink } from '@angular/router';
import { OrderResponse } from '../Models/Order.model';
import { OrderServices } from '../Services/order-services';

@Component({
  selector: 'app-order-status',
  imports: [RouterLink, DatePipe],
  templateUrl: './order-status.html',
  styleUrl: './order-status.css',
})
export class OrderStatus {
  orderId: number = -1;
  order: OrderResponse | null = null;
  errorMessage: string = '';

  constructor(
    private routerParam: ActivatedRoute,
    private orderServices: OrderServices,
    private cdr: ChangeDetectorRef
  ) {}

  ngOnInit(): void {
    this.orderId = Number(this.routerParam.snapshot.paramMap.get('id'));
    this.loadOrder();
  }

  loadOrder(): void {
    this.orderServices.GetOrderById(this.orderId).subscribe(
      (Response) => {
        this.order = Response;
        this.cdr.detectChanges();
      },
      (Error) => {
        console.error('Error loading order:', Error);
        this.errorMessage = 'Order not found or access denied';
        this.cdr.detectChanges();
      }
    );
  }
}
