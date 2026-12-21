export interface AddToCart {
  productId: number;
  quantity: number;
}

export interface UpdateCartQty {
  quantity: number;
}

export interface CartItem {
  cartItemId: number;
  productId: number;
  productName: string;
  size: string;
  price: number;
  stockQuantity: number;
  quantity: number;
  lineTotal: number;
  imageUrl?: string | null;
}
