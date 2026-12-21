import { DatePipe } from '@angular/common';
import { ChangeDetectorRef, Component } from '@angular/core';
import { OrderResponse } from '../Models/Order.model';
import { OrderServices } from '../Services/order-services';

@Component({
  selector: 'app-orders',
  imports: [DatePipe],
  templateUrl: './orders.html',
  styleUrl: './orders.css',
})
export class Orders {
  orders: OrderResponse[] = [];
  statuses: string[] = [
    'Confirmed',
    'Preparing',
    'OutForDelivery',
    'Delivered',
    'Cancelled',
  ];
  message: string = '';
  errorMessage: string = '';

  constructor(
    private orderServices: OrderServices,
    private cdr: ChangeDetectorRef
  ) {}

  ngOnInit(): void {
    this.loadOrders();
  }

  loadOrders(): void {
    this.orderServices.GetAllOrders().subscribe(
      (Response) => {
        this.orders = Response;
        this.cdr.detectChanges();
      },
      (Error) => {
        console.error('Error loading orders:', Error);
        this.errorMessage = 'Failed to load orders';
        this.cdr.detectChanges();
      }
    );
  }

  updateStatus(orderId: number, status: string): void {
    this.message = '';
    this.errorMessage = '';

    this.orderServices.UpdateStatus(orderId, { status: status }).subscribe(
      (Response) => {
        console.log('Order status updated:', Response);
        this.message = 'Order #' + orderId + ' updated to ' + Response.status;
        this.loadOrders();
        this.cdr.detectChanges();
      },
      (Error) => {
        console.error('Error updating order status:', Error);
        this.errorMessage = 'Unable to update order status';
        this.cdr.detectChanges();
      }
    );
  }
}
