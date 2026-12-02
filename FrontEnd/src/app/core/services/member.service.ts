import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';
import { ApiResponse } from '../../models/api-response.model';
import { Member, CreateMemberRequest, UpdateMemberRequest } from '../../models/member.model';

@Injectable({ providedIn: 'root' })
export class MemberService {
  private readonly apiUrl = `${environment.apiUrl}/members`;

  constructor(private http: HttpClient) {}

  getAll(): Observable<ApiResponse<Member[]>> {
    return this.http.get<ApiResponse<Member[]>>(this.apiUrl);
  }

  getById(id: number): Observable<ApiResponse<Member>> {
    return this.http.get<ApiResponse<Member>>(`${this.apiUrl}/${id}`);
  }

  getByEmail(email: string): Observable<ApiResponse<Member>> {
    return this.http.get<ApiResponse<Member>>(`${this.apiUrl}/by-email?email=${encodeURIComponent(email)}`);
  }

  create(request: CreateMemberRequest): Observable<ApiResponse<{ memberId: number }>> {
    return this.http.post<ApiResponse<{ memberId: number }>>(this.apiUrl, request);
  }

  update(id: number, request: UpdateMemberRequest): Observable<ApiResponse<null>> {
    return this.http.put<ApiResponse<null>>(`${this.apiUrl}/${id}`, request);
  }

  delete(id: number): Observable<ApiResponse<null>> {
    return this.http.delete<ApiResponse<null>>(`${this.apiUrl}/${id}`);
  }
}
