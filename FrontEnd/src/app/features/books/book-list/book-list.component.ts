import { Component, OnInit, inject, signal, computed } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { ActivatedRoute, Router, RouterLink } from '@angular/router';
import { BookService } from '../../../core/services/book.service';
import { CategoryService } from '../../../core/services/category.service';
import { AuthorService } from '../../../core/services/author.service';
import { PublisherService } from '../../../core/services/publisher.service';
import { AuthService } from '../../../core/services/auth.service';
import { ToastService } from '../../../core/services/toast.service';
import { Book } from '../../../models/book.model';
import { Category } from '../../../models/category.model';
import { Author } from '../../../models/author.model';
import { Publisher } from '../../../models/publisher.model';

@Component({
  selector: 'app-book-list',
  standalone: true,
  imports: [CommonModule, FormsModule, RouterLink],
  templateUrl: './book-list.component.html',
  styleUrl: './book-list.component.css'
})
export class BookList implements OnInit {
  private bookService = inject(BookService);
  private categoryService = inject(CategoryService);
  private authorService = inject(AuthorService);
  private publisherService = inject(PublisherService);
  public auth = inject(AuthService);
  private toast = inject(ToastService);
  private route = inject(ActivatedRoute);
  private router = inject(Router);

  // Raw data signals
  allBooks = signal<Book[]>([]);
  categories = signal<Category[]>([]);
  authors = signal<Author[]>([]);
  publishers = signal<Publisher[]>([]);
  loading = signal<boolean>(true);

  // Filter / Search / Sort state
  searchTerm = signal<string>('');
  selectedCategory = signal<number | null>(null);
  selectedAuthor = signal<number | null>(null);
  selectedPublisher = signal<number | null>(null);
  selectedAvailability = signal<'all' | 'available' | 'unavailable'>('all');
  selectedSort = signal<'title-asc' | 'title-desc' | 'year-desc' | 'year-asc'>('title-asc');

  // Check if current view is inside Admin
  isAdminView = computed(() => this.router.url.startsWith('/admin'));

  // Computed filtered & sorted books
  filteredBooks = computed(() => {
    let list = this.allBooks();

    // 1. Text Search (Title, ISBN, Category, Publisher)
    const query = this.searchTerm().trim().toLowerCase();
    if (query) {
      list = list.filter(b =>
        b.title.toLowerCase().includes(query) ||
        (b.isbn && b.isbn.toLowerCase().includes(query)) ||
        (b.categoryName && b.categoryName.toLowerCase().includes(query)) ||
        (b.publisherName && b.publisherName.toLowerCase().includes(query))
      );
    }

    // 2. Category filter
    if (this.selectedCategory() !== null) {
      list = list.filter(b => b.categoryId === this.selectedCategory());
    }

    // 3. Publisher filter
    if (this.selectedPublisher() !== null) {
      list = list.filter(b => b.publisherId === this.selectedPublisher());
    }

    // 4. Availability filter
    if (this.selectedAvailability() === 'available') {
      list = list.filter(b => b.availableCopies > 0);
    } else if (this.selectedAvailability() === 'unavailable') {
      list = list.filter(b => b.availableCopies <= 0);
    }

    // 5. Sorting
    const sort = this.selectedSort();
    return [...list].sort((a, b) => {
      if (sort === 'title-asc') return a.title.localeCompare(b.title, 'ar');
      if (sort === 'title-desc') return b.title.localeCompare(a.title, 'ar');
      if (sort === 'year-desc') return (b.publicationYear || 0) - (a.publicationYear || 0);
      if (sort === 'year-asc') return (a.publicationYear || 0) - (b.publicationYear || 0);
      return 0;
    });
  });

  ngOnInit(): void {
    // Read route query parameters (e.g. from Home page clicks)
    this.route.queryParams.subscribe(params => {
      if (params['search']) {
        this.searchTerm.set(params['search']);
      }
      if (params['categoryId']) {
        this.selectedCategory.set(+params['categoryId']);
      }
      if (params['publisherId']) {
        this.selectedPublisher.set(+params['publisherId']);
      }
    });

    this.loadInitialData();
  }

  loadInitialData(): void {
    this.loading.set(true);

    this.bookService.getAll().subscribe({
      next: res => {
        if (res.success && res.data) {
          this.allBooks.set(res.data);
        }
        this.loading.set(false);
      },
      error: err => {
        this.toast.error('فشل تحميل قائمة الكتب');
        this.loading.set(false);
      }
    });

    this.categoryService.getAll().subscribe({
      next: res => { if (res.success && res.data) this.categories.set(res.data); }
    });

    this.authorService.getAll().subscribe({
      next: res => { if (res.success && res.data) this.authors.set(res.data); }
    });

    this.publisherService.getAll().subscribe({
      next: res => { if (res.success && res.data) this.publishers.set(res.data); }
    });
  }

  onCategoryChange(val: string): void {
    this.selectedCategory.set(val === '' ? null : +val);
  }

  onPublisherChange(val: string): void {
    this.selectedPublisher.set(val === '' ? null : +val);
  }

  onAvailabilityChange(val: any): void {
    this.selectedAvailability.set(val);
  }

  onSortChange(val: any): void {
    this.selectedSort.set(val);
  }

  resetFilters(): void {
    this.searchTerm.set('');
    this.selectedCategory.set(null);
    this.selectedAuthor.set(null);
    this.selectedPublisher.set(null);
    this.selectedAvailability.set('all');
    this.selectedSort.set('title-asc');
    this.router.navigate([], { queryParams: {} });
  }

  getCoverUrl(cover: string | null): string {
    return this.bookService.getCoverUrl(cover);
  }

  onImgError(event: Event): void {
    (event.target as HTMLImageElement).src = 'assets/no-cover.png';
  }

  deleteBook(book: Book, event: Event): void {
    event.stopPropagation();
    event.preventDefault();
    if (confirm(`هل أنت متأكد من حذف كتاب "${book.title}" نهائياً؟`)) {
      this.bookService.delete(book.bookId).subscribe({
        next: res => {
          if (res.success) {
            this.toast.success('تم حذف الكتاب بنجاح');
            this.allBooks.update(books => books.filter(b => b.bookId !== book.bookId));
          } else {
            this.toast.error(res.message || 'فشل حذف الكتاب');
          }
        },
        error: () => this.toast.error('حدث خطأ أثناء الحذف')
      });
    }
  }

  getBookDetailUrl(bookId: number): string {
    if (this.isAdminView()) return `/admin/books/${bookId}`;
    if (this.auth.isMember()) return `/portal/books/${bookId}`;
    return `/books/${bookId}`;
  }
}
