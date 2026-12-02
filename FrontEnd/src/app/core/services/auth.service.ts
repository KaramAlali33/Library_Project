import { Injectable, signal } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable, tap } from 'rxjs';
import { environment } from '../../../environments/environment';
import { ApiResponse } from '../../models/api-response.model';
import { LoginRequest, RegisterRequest, AuthResponse, CurrentUser } from '../../models/auth.model';

@Injectable({ providedIn: 'root' })
export class AuthService {
  private readonly apiUrl = environment.apiUrl;
  private readonly TOKEN_KEY = 'madarik_token';
  private readonly USER_KEY = 'madarik_user';

  currentUser = signal<CurrentUser | null>(this.loadUserFromStorage());

  constructor(private http: HttpClient) {}

  login(request: LoginRequest): Observable<ApiResponse<AuthResponse>> {
    return this.http.post<ApiResponse<AuthResponse>>(`${this.apiUrl}/auth/login`, request).pipe(
      tap(res => {
        if (res.success && res.data) {
          const user: CurrentUser = {
            token: res.data.token,
            role: res.data.role,
            roleId: res.data.roleId,
            memberId: res.data.memberId,
            username: res.data.username,
            fullName: res.data.fullName
          };
          localStorage.setItem(this.TOKEN_KEY, res.data.token);
          localStorage.setItem(this.USER_KEY, JSON.stringify(user));
          this.currentUser.set(user);
        }
      })
    );
  }

  register(request: RegisterRequest): Observable<ApiResponse<AuthResponse>> {
    return this.http.post<ApiResponse<AuthResponse>>(`${this.apiUrl}/auth/register`, request).pipe(
      tap(res => {
        if (res.success && res.data?.token) {
          const user: CurrentUser = {
            token: res.data.token,
            role: res.data.role ?? 'Member',
            roleId: res.data.roleId ?? 2,
            memberId: res.data.memberId,
            username: res.data.username,
            fullName: res.data.fullName ?? request.fullName
          };
          localStorage.setItem(this.TOKEN_KEY, res.data.token);
          localStorage.setItem(this.USER_KEY, JSON.stringify(user));
          this.currentUser.set(user);
        }
      })
    );
  }

  logout(): void {
    localStorage.removeItem(this.TOKEN_KEY);
    localStorage.removeItem(this.USER_KEY);
    this.currentUser.set(null);
  }

  getToken(): string | null {
    return localStorage.getItem(this.TOKEN_KEY);
  }

  isLoggedIn(): boolean {
    return !!this.getToken();
  }

  isAdmin(): boolean {
    return this.currentUser()?.role === 'Admin';
  }

  isMember(): boolean {
    return this.currentUser()?.role === 'Member';
  }

  private loadUserFromStorage(): CurrentUser | null {
    const raw = localStorage.getItem(this.USER_KEY);
    if (!raw) return null;
    try { return JSON.parse(raw) as CurrentUser; }
    catch { return null; }
  }
}
