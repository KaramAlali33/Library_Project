import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { map } from 'rxjs/operators';
import { environment } from '../../../environments/environment';
import { ApiResponse } from '../../models/api-response.model';
import { Category, CreateCategoryRequest, UpdateCategoryRequest } from '../../models/category.model';

@Injectable({ providedIn: 'root' })
export class CategoryService {
  private readonly apiUrl = `${environment.apiUrl}/categories`;

  constructor(private http: HttpClient) {}

  getAll(): Observable<ApiResponse<Category[]>> {
    return this.http.get<ApiResponse<Category[]>>(this.apiUrl).pipe(
      map(res => {
        if (res.data && Array.isArray(res.data)) {
          res.data = res.data.map(c => {
            const raw = c as any;
            const name = raw.name || raw.categoryName || '';
            return {
              ...c,
              name,
              categoryName: name
            };
          });
        }
        return res;
      })
    );
  }

  getById(id: number): Observable<ApiResponse<Category>> {
    return this.http.get<ApiResponse<Category>>(`${this.apiUrl}/${id}`).pipe(
      map(res => {
        if (res.data) {
          const raw = res.data as any;
          const name = raw.name || raw.categoryName || '';
          res.data = {
            ...res.data,
            name,
            categoryName: name
          };
        }
        return res;
      })
    );
  }

  create(request: CreateCategoryRequest): Observable<ApiResponse<null>> {
    return this.http.post<ApiResponse<null>>(this.apiUrl, request);
  }

  update(id: number, request: UpdateCategoryRequest): Observable<ApiResponse<null>> {
    return this.http.put<ApiResponse<null>>(`${this.apiUrl}/${id}`, request);
  }

  delete(id: number): Observable<ApiResponse<null>> {
    return this.http.delete<ApiResponse<null>>(`${this.apiUrl}/${id}`);
  }
}
