import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { Category, CategoryDTO } from '../Models/Category.model';

@Injectable({
  providedIn: 'root',
})
export class CategoryServices {
  linkageurl: string = 'http://localhost:5273/api/Categories/GetAll';

  constructor(private xt: HttpClient) {}

  GetCategoryList(): Observable<Category[]> {
    return this.xt.get<Category[]>(this.linkageurl);
  }

  GetCategoryById(id: number): Observable<Category> {
    return this.xt.get<Category>('http://localhost:5273/api/Categories/GetById/' + id);
  }

  AddCategory(data: CategoryDTO): Observable<Category> {
    return this.xt.post<Category>('http://localhost:5273/api/Categories/Create', data);
  }

  UpdateCategory(id: number, data: CategoryDTO): Observable<Category> {
    return this.xt.put<Category>('http://localhost:5273/api/Categories/Update/' + id, data);
  }

  DeleteCategory(id: number): Observable<string> {
    return this.xt.delete('http://localhost:5273/api/Categories/Delete/' + id, {
      responseType: 'text',
    });
  }
}
