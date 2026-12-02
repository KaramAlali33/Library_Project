import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';
import { ApiResponse } from '../../models/api-response.model';
import { BorrowingRule, CreateBorrowingRuleRequest, UpdateBorrowingRuleRequest } from '../../models/borrowing-rule.model';

@Injectable({ providedIn: 'root' })
export class BorrowingRuleService {
  private readonly apiUrl = `${environment.apiUrl}/borrowing-rules`;

  constructor(private http: HttpClient) {}

  getAll(): Observable<ApiResponse<BorrowingRule[]>> {
    return this.http.get<ApiResponse<BorrowingRule[]>>(this.apiUrl);
  }

  getActive(): Observable<ApiResponse<BorrowingRule>> {
    return this.http.get<ApiResponse<BorrowingRule>>(`${this.apiUrl}/active`);
  }

  getById(id: number): Observable<ApiResponse<BorrowingRule>> {
    return this.http.get<ApiResponse<BorrowingRule>>(`${this.apiUrl}/${id}`);
  }

  create(request: CreateBorrowingRuleRequest): Observable<ApiResponse<null>> {
    return this.http.post<ApiResponse<null>>(this.apiUrl, request);
  }

  update(id: number, request: UpdateBorrowingRuleRequest): Observable<ApiResponse<null>> {
    return this.http.put<ApiResponse<null>>(`${this.apiUrl}/${id}`, request);
  }

  delete(id: number): Observable<ApiResponse<null>> {
    return this.http.delete<ApiResponse<null>>(`${this.apiUrl}/${id}`);
  }
}
