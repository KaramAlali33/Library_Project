import { Component, OnInit, inject, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { Router, RouterLink } from '@angular/router';
import { FormsModule } from '@angular/forms';
import { BookService } from '../../core/services/book.service';
import { CategoryService } from '../../core/services/category.service';
import { AuthorService } from '../../core/services/author.service';
import { PublisherService } from '../../core/services/publisher.service';
import { DashboardService } from '../../core/services/dashboard.service';
import { AuthService } from '../../core/services/auth.service';
import { Book } from '../../models/book.model';
import { Category } from '../../models/category.model';
import { Author } from '../../models/author.model';
import { Publisher } from '../../models/publisher.model';
import { PopularBook } from '../../models/dashboard.model';

@Component({
  selector: 'app-home',
  standalone: true,
  imports: [CommonModule, RouterLink, FormsModule],
  templateUrl: './home.component.html',
  styleUrl: './home.component.css'
})
export class HomeComponent implements OnInit {
  private bookService = inject(BookService);
  private categoryService = inject(CategoryService);
  private authorService = inject(AuthorService);
  private publisherService = inject(PublisherService);
  private dashboardService = inject(DashboardService);
  public auth = inject(AuthService);
  private router = inject(Router);

  // Search form
  searchQuery = '';
  selectedCategory: number | '' = '';

  // Data signals
  categories = signal<Category[]>([]);
  featuredBooks = signal<Book[]>([]);
  newArrivals = signal<Book[]>([]);
  popularBooks = signal<PopularBook[]>([]);
  authors = signal<Author[]>([]);
  publishers = signal<Publisher[]>([]);

  loading = signal(true);

  // Predefined icons for categories
  categoryIcons: { [key: string]: string } = {
    'Fiction': 'bi-book-half',
    'Science': 'bi-gear-wide-connected',
    'Technology': 'bi-laptop',
    'History': 'bi-bank',
    'Education': 'bi-mortarboard',
    'أدب وروايات': 'bi-book-half',
    'علوم': 'bi-gear-wide-connected',
    'تكنولوجيا': 'bi-laptop',
    'تاريخ': 'bi-bank',
    'تعليم': 'bi-mortarboard'
  };

  ngOnInit(): void {
    this.loadData();
  }

  loadData(): void {
    this.loading.set(true);

    // Fetch categories
    this.categoryService.getAll().subscribe({
      next: res => {
        if (res.success && res.data) {
          this.categories.set(res.data);
        }
      }
    });

    // Fetch featured books
    this.bookService.getFeatured().subscribe({
      next: res => {
        if (res.success && res.data) {
          this.featuredBooks.set(res.data.slice(0, 4));
        }
      }
    });

    // Fetch new arrivals
    this.bookService.getNewArrivals(8).subscribe({
      next: res => {
        if (res.success && res.data) {
          this.newArrivals.set(res.data.slice(0, 4));
        }
      }
    });

    // Fetch popular books
    this.dashboardService.getPopularBooks(4).subscribe({
      next: res => {
        if (res.success && res.data) {
          this.popularBooks.set(res.data);
        }
        this.loading.set(false);
      },
      error: () => this.loading.set(false)
    });

    // Fetch authors & publishers for quick navigation
    this.authorService.getAll().subscribe({
      next: res => {
        if (res.success && res.data) {
          this.authors.set(res.data.slice(0, 6));
        }
      }
    });

    this.publisherService.getAll().subscribe({
      next: res => {
        if (res.success && res.data) {
          this.publishers.set(res.data.slice(0, 6));
        }
      }
    });
  }

  onSearch(): void {
    const queryParams: any = {};
    if (this.searchQuery.trim()) {
      queryParams.search = this.searchQuery.trim();
    }
    if (this.selectedCategory) {
      queryParams.categoryId = this.selectedCategory;
    }
    this.router.navigate(['/books'], { queryParams });
  }

  getCategoryIcon(name: string): string {
    return this.categoryIcons[name] || 'bi-bookmarks';
  }

  getCoverUrl(cover: string | null): string {
    return this.bookService.getCoverUrl(cover);
  }

  onImgError(event: Event): void {
    (event.target as HTMLImageElement).src = 'assets/no-cover.png';
  }

  logout(): void {
    this.auth.logout();
    this.router.navigate(['/']);
  }
}
