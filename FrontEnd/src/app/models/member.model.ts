export interface Member {
  memberId: number;
  fullName: string;
  email: string;
  phone: string | null;
  address: string | null;
  membershipDate: string | null;
  status: string;
}

export interface CreateMemberRequest {
  fullName: string;
  email: string;
  phone: string;
  address: string;
}

export interface UpdateMemberRequest {
  fullName: string;
  email: string;
  phone: string;
  address: string;
  status: string;
}
