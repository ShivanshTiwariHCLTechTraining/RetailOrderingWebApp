export interface Product {
  productId: number;
  productName: string;
  size: string;
  price: number;
  stockQuantity: number;
  imageUrl?: string | null;
  isActive: boolean;
  brandId: number;
  categoryId: number;
  packagingId: number;
}

export interface ProductDTO {
  productName: string;
  size: string;
  price: number;
  stockQuantity: number;
  imageUrl?: string | null;
  isActive: boolean;
  brandId: number;
  categoryId: number;
  packagingId: number;
}
