import { ChangeDetectorRef, Component } from '@angular/core';
import { FormBuilder, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';
import { Router, RouterLink } from '@angular/router';
import { CartItem } from '../Models/Cart.model';
import { CartServices } from '../Services/cart-services';
import { OrderServices } from '../Services/order-services';

@Component({
  selector: 'app-cart',
  imports: [ReactiveFormsModule, RouterLink],
  templateUrl: './cart.html',
  styleUrl: './cart.css',
})
export class Cart {
  cartItems: CartItem[] = [];
  totalAmount: number = 0;
  orderForm: FormGroup;
  message: string = '';
  errorMessage: string = '';

  constructor(
    private cartServices: CartServices,
    private orderServices: OrderServices,
    private fb: FormBuilder,
    private router: Router,
    private cdr: ChangeDetectorRef
  ) {
    this.orderForm = this.fb.group({
      deliveryAddress: ['', Validators.required],
    });
  }

  ngOnInit(): void {
    this.loadCart();
  }

  loadCart(): void {
    this.cartServices.GetMyCart().subscribe(
      (Response) => {
        this.cartItems = Response;
        this.calculateTotal();
        this.cdr.detectChanges();
      },
      (Error) => {
        console.error('Error loading cart:', Error);
        this.errorMessage = 'Unable to load cart';
        this.cdr.detectChanges();
      }
    );
  }

  calculateTotal(): void {
    let sum = 0;
    for (let i = 0; i < this.cartItems.length; i++) {
      sum = sum + this.cartItems[i].lineTotal;
    }
    this.totalAmount = sum;
  }

  increaseQty(item: CartItem): void {
    this.message = '';
    this.errorMessage = '';

    if (item.quantity >= item.stockQuantity) {
      this.errorMessage = 'Only ' + item.stockQuantity + ' available in stock';
      return;
    }

    this.cartServices.UpdateQty(item.cartItemId, { quantity: item.quantity + 1 }).subscribe(
      (Response) => {
        this.loadCart();
      },
      (Error) => {
        console.error('Update qty error:', Error);
        this.errorMessage = 'Unable to update quantity';
        this.cdr.detectChanges();
      }
    );
  }

  decreaseQty(item: CartItem): void {
    this.message = '';
    this.errorMessage = '';

    if (item.quantity <= 1) {
      this.removeItem(item.cartItemId);
      return;
    }

    this.cartServices.UpdateQty(item.cartItemId, { quantity: item.quantity - 1 }).subscribe(
      (Response) => {
        this.loadCart();
      },
      (Error) => {
        console.error('Update qty error:', Error);
        this.errorMessage = 'Unable to update quantity';
        this.cdr.detectChanges();
      }
    );
  }

  removeItem(cartItemId: number): void {
    this.message = '';
    this.errorMessage = '';

    this.cartServices.RemoveItem(cartItemId).subscribe(
      (Response) => {
        console.log(Response);
        this.loadCart();
      },
      (Error) => {
        console.error('Remove item error:', Error);
        this.errorMessage = 'Unable to remove item';
        this.cdr.detectChanges();
      }
    );
  }

  clearCart(): void {
    this.message = '';
    this.errorMessage = '';

    this.cartServices.ClearCart().subscribe(
      (Response) => {
        console.log(Response);
        this.cartItems = [];
        this.totalAmount = 0;
        this.message = 'Cart cleared';
        this.cdr.detectChanges();
      },
      (Error) => {
        console.error('Clear cart error:', Error);
        this.errorMessage = 'Unable to clear cart';
        this.cdr.detectChanges();
      }
    );
  }

  placeOrder(): void {
    this.message = '';
    this.errorMessage = '';

    if (this.cartItems.length === 0) {
      this.errorMessage = 'Cart is empty';
      return;
    }

    if (this.orderForm.invalid) {
      this.orderForm.markAllAsTouched();
      return;
    }

    this.orderServices.PlaceOrder(this.orderForm.value).subscribe(
      (Response) => {
        console.log('Order placed:', Response);
        this.router.navigate(['/orders', Response.orderId]);
      },
      (Error) => {
        console.error('Order placement failed:', Error);
        this.errorMessage = 'Unable to place order. Check item stock and try again.';
        this.cdr.detectChanges();
      }
    );
  }
}
