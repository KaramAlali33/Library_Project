import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';
import { ApiResponse } from '../../models/api-response.model';
import { UserAccount, CreateUserRequest, UpdateUserRequest } from '../../models/user.model';

@Injectable({ providedIn: 'root' })
export class UserService {
  private readonly apiUrl = `${environment.apiUrl}/logins`;

  constructor(private http: HttpClient) {}

  getAll(): Observable<ApiResponse<UserAccount[]>> {
    return this.http.get<ApiResponse<UserAccount[]>>(this.apiUrl);
  }

  getById(id: number): Observable<ApiResponse<UserAccount>> {
    return this.http.get<ApiResponse<UserAccount>>(`${this.apiUrl}/${id}`);
  }

  create(request: CreateUserRequest): Observable<ApiResponse<null>> {
    return this.http.post<ApiResponse<null>>(this.apiUrl, request);
  }

  update(id: number, request: UpdateUserRequest): Observable<ApiResponse<null>> {
    return this.http.put<ApiResponse<null>>(`${this.apiUrl}/${id}`, request);
  }

  delete(id: number): Observable<ApiResponse<null>> {
    return this.http.delete<ApiResponse<null>>(`${this.apiUrl}/${id}`);
  }
}
