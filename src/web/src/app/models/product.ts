export interface Product {
  id: number;
  internalReference: string;
  name: string;
  price: number;
  description: string | null;
  stock: number;
  version: string;
  createdAt: string;
  updatedAt: string | null;
}


export interface PagedResponse<T> {
  items: T[];
  page: number;
  pageSize: number;
  totalCount: number;
}


export interface ProductRequest{
  internalReference: string;
  name: string;
  price: number;
  description?: string | null;
}

export interface CreateProductRequest  extends ProductRequest {
  stock?: number;
}

export interface UpdateProductRequest extends ProductRequest {
  version: string;
}