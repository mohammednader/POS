export interface ShopProduct {
  id: string;
  sku: string;
  name: string;
  nameAr: string;
  category: string;
  brand: string;
  price: number;
  originalPrice?: number;
  discountPercent?: number;
  rating: number;
  reviewCount: number;
  imageUrl: string;
  freeShipping: boolean;
  inStock: boolean;
  isFlashSale?: boolean;
}

export interface CartLine {
  product: ShopProduct;
  quantity: number;
}
