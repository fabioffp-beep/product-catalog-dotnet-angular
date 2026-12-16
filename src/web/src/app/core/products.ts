import { HttpClient, HttpParams } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { PagedResponse, Product, CreateProductRequest, UpdateProductRequest } from '../models/product';



@Injectable({ providedIn: 'root' })
export class ProductsService {
  private readonly http = inject(HttpClient);
  private readonly baseUrl = '/api/products';

  getList(page: number, pageSize: number, sortBy?: string, descending = false) {
    let params = new HttpParams()
      .set('page', page)
      .set('pageSize', pageSize)
      .set('descending', descending);
    if (sortBy) params = params.set('sortBy', sortBy);
    return this.http.get<PagedResponse<Product>>(this.baseUrl, { params });
  }

  getById(id: number) {
    return this.http.get<Product>(`${this.baseUrl}/${id}`);
  }

  create(request:CreateProductRequest){   
    return this.http.post<Product>(this.baseUrl,request);
  }

  update(id: number,request: UpdateProductRequest){
    return this.http.put<Product>(`${this.baseUrl}/${id}`, request);
  }

  searchByName(searchParam:string){   
    const params = new HttpParams().set('name', searchParam);
    return this.http.get<Product[]>(`${this.baseUrl}/search`,{params});
  }

  byStockLevel(min:number, max: number){
    const params = new HttpParams()
      .set('min', min)
      .set('max', max);
        return this.http.get<Product[]>(`${this.baseUrl}/stock-level`, {params});
  }

  decrementStock(id:number,quantity: number){      
    return this.http.post<Product>(`${this.baseUrl}/${id}/decrement-stock/${quantity}`, null);
  }


  addToStock(id:number,quantity: number){  
    return this.http.post<Product>(`${this.baseUrl}/${id}/add-to-stock/${quantity}`, null);
  }

  delete(id:number){
    return this.http.delete<void>(`${this.baseUrl}/${id}`);
  }

}