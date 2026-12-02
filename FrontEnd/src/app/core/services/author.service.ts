import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { map } from 'rxjs/operators';
import { environment } from '../../../environments/environment';
import { ApiResponse } from '../../models/api-response.model';
import { Author, CreateAuthorRequest, UpdateAuthorRequest } from '../../models/author.model';

@Injectable({ providedIn: 'root' })
export class AuthorService {
  private readonly apiUrl = `${environment.apiUrl}/authors`;

  constructor(private http: HttpClient) {}

  getAll(): Observable<ApiResponse<Author[]>> {
    return this.http.get<ApiResponse<Author[]>>(this.apiUrl).pipe(
      map(res => {
        if (res.data && Array.isArray(res.data)) {
          res.data = res.data.map(a => {
            const raw = a as any;
            const name = raw.name || raw.authorName || '';
            return {
              ...a,
              name,
              authorName: name
            };
          });
        }
        return res;
      })
    );
  }

  getById(id: number): Observable<ApiResponse<Author>> {
    return this.http.get<ApiResponse<Author>>(`${this.apiUrl}/${id}`).pipe(
      map(res => {
        if (res.data) {
          const raw = res.data as any;
          const name = raw.name || raw.authorName || '';
          res.data = {
            ...res.data,
            name,
            authorName: name
          };
        }
        return res;
      })
    );
  }

  create(request: CreateAuthorRequest): Observable<ApiResponse<null>> {
    return this.http.post<ApiResponse<null>>(this.apiUrl, request);
  }

  update(id: number, request: UpdateAuthorRequest): Observable<ApiResponse<null>> {
    return this.http.put<ApiResponse<null>>(`${this.apiUrl}/${id}`, request);
  }

  delete(id: number): Observable<ApiResponse<null>> {
    return this.http.delete<ApiResponse<null>>(`${this.apiUrl}/${id}`);
  }
}
