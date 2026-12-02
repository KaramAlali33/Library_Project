import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { map } from 'rxjs/operators';
import { environment } from '../../../environments/environment';
import { ApiResponse } from '../../models/api-response.model';
import { Publisher, CreatePublisherRequest, UpdatePublisherRequest } from '../../models/publisher.model';

@Injectable({ providedIn: 'root' })
export class PublisherService {
  private readonly apiUrl = `${environment.apiUrl}/publishers`;

  constructor(private http: HttpClient) {}

  getAll(): Observable<ApiResponse<Publisher[]>> {
    return this.http.get<ApiResponse<Publisher[]>>(this.apiUrl).pipe(
      map(res => {
        if (res.data && Array.isArray(res.data)) {
          res.data = res.data.map(p => {
            const raw = p as any;
            const name = raw.name || raw.publisherName || '';
            return {
              ...p,
              name,
              publisherName: name
            };
          });
        }
        return res;
      })
    );
  }

  getById(id: number): Observable<ApiResponse<Publisher>> {
    return this.http.get<ApiResponse<Publisher>>(`${this.apiUrl}/${id}`).pipe(
      map(res => {
        if (res.data) {
          const raw = res.data as any;
          const name = raw.name || raw.publisherName || '';
          res.data = {
            ...res.data,
            name,
            publisherName: name
          };
        }
        return res;
      })
    );
  }

  create(request: CreatePublisherRequest): Observable<ApiResponse<null>> {
    return this.http.post<ApiResponse<null>>(this.apiUrl, request);
  }

  update(id: number, request: UpdatePublisherRequest): Observable<ApiResponse<null>> {
    return this.http.put<ApiResponse<null>>(`${this.apiUrl}/${id}`, request);
  }

  delete(id: number): Observable<ApiResponse<null>> {
    return this.http.delete<ApiResponse<null>>(`${this.apiUrl}/${id}`);
  }
}
