import { Component, OnInit, inject, signal, computed } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterLink } from '@angular/router';
import { DashboardService } from '../../../core/services/dashboard.service';
import { BorrowingService } from '../../../core/services/borrowing.service';
import { BookService } from '../../../core/services/book.service';
import { AuthService } from '../../../core/services/auth.service';
import { ToastService } from '../../../core/services/toast.service';
import { DashboardStats, ChartItem, PopularBook } from '../../../models/dashboard.model';
import { Borrowing } from '../../../models/borrowing.model';

@Component({
  selector: 'app-dashboard',
  standalone: true,
  imports: [CommonModule, RouterLink],
  templateUrl: './dashboard.component.html',
  styleUrl: './dashboard.component.css'
})
export class Dashboard implements OnInit {
  private dashboardService = inject(DashboardService);
  private borrowingService = inject(BorrowingService);
  private bookService = inject(BookService);
  public auth = inject(AuthService);
  private toast = inject(ToastService);

  stats = signal<DashboardStats | null>(null);
  chartData = signal<ChartItem[]>([]);
  popularBooks = signal<PopularBook[]>([]);
  overdueList = signal<Borrowing[]>([]);
  loading = signal<boolean>(true);

  // Maximum count in chart data to scale bars
  maxChartCount = computed(() => {
    const data = this.chartData();
    if (data.length === 0) return 1;
    return Math.max(...data.map(d => d.borrowingCount), 1);
  });

  // Total borrowings across categories for percentage calculation
  totalChartBorrowings = computed(() => {
    return this.chartData().reduce((acc, curr) => acc + curr.borrowingCount, 0);
  });

  // Quick navigation modules
  navModules = [
    { title: 'إدارة الكتب', desc: 'إضافة وتعديل وحذف الكتب والنسخ', icon: 'bi-book', route: '/admin/books', badge: 'كتب' },
    { title: 'إدارة الاستعارات', desc: 'اعتماد الطلبات وتسجيل الإرجاع والغرامات', icon: 'bi-arrow-left-right', route: '/admin/borrowings', badge: 'استعارات' },
    { title: 'إدارة الأعضاء', desc: 'سجلات المستفيدين ومتابعة العضويات', icon: 'bi-people', route: '/admin/members', badge: 'أعضاء' },
    { title: 'التصنيفات', desc: 'تنظيم الكتب وإدارة الأقسام والرفوف', icon: 'bi-tags', route: '/admin/categories', badge: 'تصنيفات' },
    { title: 'المؤلفون', desc: 'قائمة المؤلفين وسيرهم الذاتية', icon: 'bi-pen', route: '/admin/authors', badge: 'مؤلفون' },
    { title: 'دور النشر', desc: 'بيانات دور النشر ومعلومات الاتصال', icon: 'bi-building', route: '/admin/publishers', badge: 'ناشرون' },
    { title: 'قواعد الإعارة', desc: 'المدد القصوى والغرامات اليومية', icon: 'bi-sliders', route: '/admin/borrowing-rules', badge: 'إعدادات' },
    { title: 'حسابات المستخدمين', desc: 'إدارة مسؤولي النظام وحسابات الدخول', icon: 'bi-shield-lock', route: '/admin/users', badge: 'أمان' },
  ];

  ngOnInit(): void {
    this.loadDashboardData();
  }

  loadDashboardData(): void {
    this.loading.set(true);

    // 1. Fetch KPI stats
    this.dashboardService.getStats().subscribe({
      next: res => {
        if (res.success && res.data) {
          this.stats.set(res.data);
        }
      },
      error: () => this.toast.error('فشل تحميل الإحصائيات العامة')
    });

    // 2. Fetch borrowing activity by category (chart)
    this.dashboardService.getChart().subscribe({
      next: res => {
        if (res.success && res.data) {
          this.chartData.set(res.data);
        }
      }
    });

    // 3. Fetch popular books
    this.dashboardService.getPopularBooks(5).subscribe({
      next: res => {
        if (res.success && res.data) {
          this.popularBooks.set(res.data);
        }
      }
    });

    // 4. Fetch overdue list for quick actions
    this.borrowingService.getOverdue().subscribe({
      next: res => {
        if (res.success && res.data) {
          this.overdueList.set(res.data.slice(0, 5));
        }
        this.loading.set(false);
      },
      error: () => this.loading.set(false)
    });
  }

  getBarPercentage(count: number): number {
    const max = this.maxChartCount();
    return Math.round((count / max) * 100);
  }

  getCategoryPercentage(count: number): number {
    const total = this.totalChartBorrowings();
    if (total === 0) return 0;
    return Math.round((count / total) * 100);
  }

  getCoverUrl(cover: string | null): string {
    return this.bookService.getCoverUrl(cover);
  }

  onImgError(event: Event): void {
    (event.target as HTMLImageElement).src = 'assets/no-cover.png';
  }
}
