import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';
import { ApiResponse } from '../../models/api-response.model';
import {
  Borrowing,
  RequestBorrowingRequest,
  ApproveBorrowingRequest,
  BorrowBookRequest,
  ReturnBookRequest,
  RejectBorrowingRequest,
  CancelBorrowingRequest
} from '../../models/borrowing.model';

@Injectable({ providedIn: 'root' })
export class BorrowingService {
  private readonly apiUrl = `${environment.apiUrl}/borrowings`;

  constructor(private http: HttpClient) {}

  getAll(): Observable<ApiResponse<Borrowing[]>> {
    return this.http.get<ApiResponse<Borrowing[]>>(this.apiUrl);
  }

  getById(id: number): Observable<ApiResponse<Borrowing>> {
    return this.http.get<ApiResponse<Borrowing>>(`${this.apiUrl}/${id}`);
  }

  getByMember(memberId: number): Observable<ApiResponse<Borrowing[]>> {
    return this.http.get<ApiResponse<Borrowing[]>>(`${this.apiUrl}/member/${memberId}`);
  }

  getActive(): Observable<ApiResponse<Borrowing[]>> {
    return this.http.get<ApiResponse<Borrowing[]>>(`${this.apiUrl}/active`);
  }

  getOverdue(): Observable<ApiResponse<Borrowing[]>> {
    return this.http.get<ApiResponse<Borrowing[]>>(`${this.apiUrl}/overdue`);
  }

  request(req: RequestBorrowingRequest): Observable<ApiResponse<{ borrowingId: number }>> {
    return this.http.post<ApiResponse<{ borrowingId: number }>>(`${this.apiUrl}/request`, req);
  }

  approve(id: number, req: ApproveBorrowingRequest): Observable<ApiResponse<null>> {
    return this.http.put<ApiResponse<null>>(`${this.apiUrl}/${id}/approve`, req);
  }

  borrow(id: number, req: BorrowBookRequest): Observable<ApiResponse<null>> {
    return this.http.put<ApiResponse<null>>(`${this.apiUrl}/${id}/borrow`, req);
  }

  return(id: number, req: ReturnBookRequest): Observable<ApiResponse<null>> {
    return this.http.put<ApiResponse<null>>(`${this.apiUrl}/${id}/return`, req);
  }

  reject(id: number, req: RejectBorrowingRequest): Observable<ApiResponse<null>> {
    return this.http.put<ApiResponse<null>>(`${this.apiUrl}/${id}/reject`, req);
  }

  cancel(id: number, req: CancelBorrowingRequest): Observable<ApiResponse<null>> {
    return this.http.put<ApiResponse<null>>(`${this.apiUrl}/${id}/cancel`, req);
  }

  payFine(id: number): Observable<ApiResponse<null>> {
    return this.http.put<ApiResponse<null>>(`${this.apiUrl}/${id}/pay-fine`, {});
  }
}
