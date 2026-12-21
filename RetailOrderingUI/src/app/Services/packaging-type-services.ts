import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { PackagingType, PackagingTypeDTO } from '../Models/PackagingType.model';

@Injectable({
  providedIn: 'root',
})
export class PackagingTypeServices {
  linkageurl: string = 'http://localhost:5273/api/PackagingTypes/GetAll';

  constructor(private xt: HttpClient) {}

  GetPackagingTypeList(): Observable<PackagingType[]> {
    return this.xt.get<PackagingType[]>(this.linkageurl);
  }

  GetPackagingTypeById(id: number): Observable<PackagingType> {
    return this.xt.get<PackagingType>('http://localhost:5273/api/PackagingTypes/GetById/' + id);
  }

  AddPackagingType(data: PackagingTypeDTO): Observable<PackagingType> {
    return this.xt.post<PackagingType>('http://localhost:5273/api/PackagingTypes/Create', data);
  }

  UpdatePackagingType(id: number, data: PackagingTypeDTO): Observable<PackagingType> {
    return this.xt.put<PackagingType>('http://localhost:5273/api/PackagingTypes/Update/' + id, data);
  }

  DeletePackagingType(id: number): Observable<string> {
    return this.xt.delete('http://localhost:5273/api/PackagingTypes/Delete/' + id, {
      responseType: 'text',
    });
  }
}
