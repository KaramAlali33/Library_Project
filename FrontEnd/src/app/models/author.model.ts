export interface Author {
  authorId: number;
  name: string;
  authorName?: string;
  biography: string | null;
}

export interface CreateAuthorRequest {
  name: string;
  biography: string;
}

export interface UpdateAuthorRequest {
  name: string;
  biography: string;
}
