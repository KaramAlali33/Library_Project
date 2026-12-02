import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { map } from 'rxjs/operators';
import { environment } from '../../../environments/environment';
import { ApiResponse } from '../../models/api-response.model';
import { Book, BookDetail, CreateBookRequest, UpdateBookRequest } from '../../models/book.model';
import { Author } from '../../models/author.model';

@Injectable({ providedIn: 'root' })
export class BookService {
  private readonly apiUrl = `${environment.apiUrl}/books`;

  constructor(private http: HttpClient) {}

  getAll(): Observable<ApiResponse<Book[]>> {
    return this.http.get<ApiResponse<Book[]>>(this.apiUrl);
  }

  getById(id: number): Observable<ApiResponse<BookDetail>> {
    return this.http.get<ApiResponse<BookDetail>>(`${this.apiUrl}/${id}`).pipe(
      map(res => {
        if (res.data) {
          const b = res.data as any;
          if (b.authors && Array.isArray(b.authors)) {
            b.authors = b.authors.map((a: any) => ({
              ...a,
              name: a.name || a.authorName || '',
              authorName: a.authorName || a.name || ''
            }));
          }
        }
        return res;
      })
    );
  }

  getFeatured(): Observable<ApiResponse<Book[]>> {
    return this.http.get<ApiResponse<Book[]>>(`${this.apiUrl}/featured`);
  }

  getNewArrivals(limit = 8): Observable<ApiResponse<Book[]>> {
    return this.http.get<ApiResponse<Book[]>>(`${this.apiUrl}/new-arrivals?limit=${limit}`);
  }

  search(query: string, categoryId?: number): Observable<ApiResponse<Book[]>> {
    let url = `${this.apiUrl}/search?query=${encodeURIComponent(query)}`;
    if (categoryId) url += `&categoryId=${categoryId}`;
    return this.http.get<ApiResponse<Book[]>>(url);
  }

  getBookAuthors(id: number): Observable<ApiResponse<Author[]>> {
    return this.http.get<ApiResponse<Author[]>>(`${this.apiUrl}/${id}/authors`).pipe(
      map(res => {
        if (res.data && Array.isArray(res.data)) {
          res.data = res.data.map((a: any) => ({
            ...a,
            name: a.name || a.authorName || '',
            authorName: a.authorName || a.name || ''
          }));
        }
        return res;
      })
    );
  }

  create(request: CreateBookRequest): Observable<ApiResponse<{ bookId: number }>> {
    return this.http.post<ApiResponse<{ bookId: number }>>(this.apiUrl, request);
  }

  update(id: number, request: UpdateBookRequest): Observable<ApiResponse<null>> {
    return this.http.put<ApiResponse<null>>(`${this.apiUrl}/${id}`, request);
  }

  delete(id: number): Observable<ApiResponse<null>> {
    return this.http.delete<ApiResponse<null>>(`${this.apiUrl}/${id}`);
  }

  uploadCover(id: number, file: File): Observable<ApiResponse<{ coverUrl: string; fileName: string }>> {
    const formData = new FormData();
    formData.append('file', file);
    return this.http.post<ApiResponse<{ coverUrl: string; fileName: string }>>(`${this.apiUrl}/${id}/cover`, formData);
  }

  deleteCover(id: number): Observable<ApiResponse<null>> {
    return this.http.delete<ApiResponse<null>>(`${this.apiUrl}/${id}/cover`);
  }

  getCoverUrl(coverImage: string | null | undefined): string {
    if (!coverImage) return 'assets/no-cover.png';
    // If it's already a full URL (http/https), return it as-is
    if (coverImage.startsWith('http://') || coverImage.startsWith('https://')) {
      return coverImage;
    }
    // Otherwise treat it as a local filename stored in wwwroot/images/covers/
    return `${environment.apiUrl.replace('/api', '')}/images/covers/${coverImage}`;
  }
}
