export interface LoginRequest {
  username: string;
  password: string;
}

export interface RegisterRequest {
  username: string;
  password: string;
  fullName: string;
  email: string;
  phone: string;
  address: string;
}

export interface AuthResponse {
  token: string;
  tokenType: string;
  role: string;
  roleId: number;
  memberId: number | null;
  username: string;
  fullName: string;
}

export interface CurrentUser {
  username: string;
  role: string;
  roleId: number;
  memberId: number | null;
  token: string;
  fullName: string;
}
