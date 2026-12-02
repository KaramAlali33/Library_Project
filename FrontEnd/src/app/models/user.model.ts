export interface UserAccount {
  loginId: number;
  username: string;
  roleId: number;
  roleName: string | null;
  memberId: number | null;
  memberName: string | null;
  memberStatus: string | null;
}

export interface CreateUserRequest {
  username: string;
  password: string;
  roleId: number;
  memberId?: number | null;
}

export interface UpdateUserRequest {
  username: string;
  password?: string;
  roleId: number;
  memberId?: number | null;
}
