export interface Book {
  bookId: number;
  title: string;
  isbn: string;
  description: string | null;
  coverImage: string | null;
  publicationYear: number | null;
  totalCopies: number;
  availableCopies: number;
  isFeatured: number | null;
  categoryId: number;
  categoryName: string | null;
  publisherId: number;
  publisherName: string | null;
  authorsList?: string | null;
}

export interface BookDetail extends Book {
  authors: Author[];
}

export interface CreateBookRequest {
  title: string;
  isbn: string;
  description: string;
  coverImage: string;
  publicationYear: number;
  totalCopies: number;
  isFeatured: number;
  categoryId: number;
  publisherId: number;
  authorIds: number[];
}

export interface UpdateBookRequest extends CreateBookRequest {
  availableCopies: number;
}

export interface Author {
  authorId: number;
  name: string;
  authorName?: string;
  biography: string | null;
}
