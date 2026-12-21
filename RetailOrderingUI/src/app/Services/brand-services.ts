import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { Brand, BrandDTO } from '../Models/Brand.model';

@Injectable({
  providedIn: 'root',
})
export class BrandServices {
  linkageurl: string = 'http://localhost:5273/api/Brands/GetAll';

  constructor(private xt: HttpClient) {}

  GetBrandList(): Observable<Brand[]> {
    return this.xt.get<Brand[]>(this.linkageurl);
  }

  GetBrandById(id: number): Observable<Brand> {
    return this.xt.get<Brand>('http://localhost:5273/api/Brands/GetById/' + id);
  }

  AddBrand(data: BrandDTO): Observable<Brand> {
    return this.xt.post<Brand>('http://localhost:5273/api/Brands/Create', data);
  }

  UpdateBrand(id: number, data: BrandDTO): Observable<Brand> {
    return this.xt.put<Brand>('http://localhost:5273/api/Brands/Update/' + id, data);
  }

  DeleteBrand(id: number): Observable<string> {
    return this.xt.delete('http://localhost:5273/api/Brands/Delete/' + id, {
      responseType: 'text',
    });
  }
}
