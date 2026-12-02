import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';
import { ApiResponse } from '../../models/api-response.model';
import { DashboardStats, ChartItem, PopularBook } from '../../models/dashboard.model';

@Injectable({ providedIn: 'root' })
export class DashboardService {
  private readonly apiUrl = `${environment.apiUrl}/dashboard`;

  constructor(private http: HttpClient) {}

  getStats(): Observable<ApiResponse<DashboardStats>> {
    return this.http.get<ApiResponse<DashboardStats>>(`${this.apiUrl}/stats`);
  }

  getChart(): Observable<ApiResponse<ChartItem[]>> {
    return this.http.get<ApiResponse<ChartItem[]>>(`${this.apiUrl}/chart`);
  }

  getPopularBooks(limit = 5): Observable<ApiResponse<PopularBook[]>> {
    return this.http.get<ApiResponse<PopularBook[]>>(`${this.apiUrl}/popular-books?limit=${limit}`);
  }
}
