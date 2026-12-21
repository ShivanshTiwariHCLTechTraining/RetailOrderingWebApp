import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { Product, ProductDTO } from '../Models/Product.model';

@Injectable({
  providedIn: 'root',
})
export class ProductServices {
  linkageurl: string = 'http://localhost:5273/api/Products/GetAll';

  constructor(private xt: HttpClient) {}

  GetProductList(): Observable<Product[]> {
    return this.xt.get<Product[]>(this.linkageurl);
  }

  GetProductById(id: number): Observable<Product> {
    return this.xt.get<Product>('http://localhost:5273/api/Products/GetById/' + id);
  }

  GetByCategory(categoryId: number): Observable<Product[]> {
    return this.xt.get<Product[]>('http://localhost:5273/api/Products/GetAll?categoryId=' + categoryId);
  }

  AddProduct(data: ProductDTO): Observable<Product> {
    return this.xt.post<Product>('http://localhost:5273/api/Products/Create', data);
  }

  UpdateProduct(id: number, data: ProductDTO): Observable<Product> {
    return this.xt.put<Product>('http://localhost:5273/api/Products/Update/' + id, data);
  }

  DeleteProduct(id: number): Observable<string> {
    return this.xt.delete('http://localhost:5273/api/Products/Delete/' + id, {
      responseType: 'text',
    });
  }
}
