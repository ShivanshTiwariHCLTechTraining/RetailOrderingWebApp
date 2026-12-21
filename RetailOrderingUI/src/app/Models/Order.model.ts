export interface PlaceOrder {
  deliveryAddress: string;
}

export interface UpdateOrderStatus {
  status: string;
}

export interface OrderItem {
  orderItemId: number;
  productId: number;
  productName: string;
  size: string;
  quantity: number;
  unitPrice: number;
  lineTotal: number;
}

export interface OrderResponse {
  orderId: number;
  userId: number;
  totalAmount: number;
  deliveryAddress: string;
  status: string;
  createdAt: string;
  items: OrderItem[];
}
