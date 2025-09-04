export interface OrderItem {
  id?: string;
  productId: string;
  productName?: string;
  quantity: number;
  unitPrice: number;
  subTotal?: number;
}

export interface Order {
  id?: string;
  customerId: string;
  customerName?: string;
  orderDate?: Date;
  totalAmount: number;
  status?: string;
  items: OrderItem[];
}

// export interface PagedResult<T> {
//   items: T[];
//   totalItems: number;
//   pageNumber: number;
//   pageSize: number;
// }

// export interface ApiResponse<T> {
//   data: T;
//   codRetorno: number;
//   mensagem?: string;
// }
