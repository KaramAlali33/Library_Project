import { Component, OnInit, inject, signal, computed } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterLink } from '@angular/router';
import { BorrowingService } from '../../../core/services/borrowing.service';
import { AuthService } from '../../../core/services/auth.service';
import { ToastService } from '../../../core/services/toast.service';
import { Borrowing, BorrowingStatus } from '../../../models/borrowing.model';

@Component({
  selector: 'app-my-borrowings',
  standalone: true,
  imports: [CommonModule, RouterLink],
  templateUrl: './my-borrowings.component.html',
  styleUrl: './my-borrowings.component.css'
})
export class MyBorrowings implements OnInit {
  private borrowingService = inject(BorrowingService);
  public auth = inject(AuthService);
  private toast = inject(ToastService);

  borrowings = signal<Borrowing[]>([]);
  loading = signal(true);
  selectedFilter = signal<string>('all');

  // Selected item for details modal
  selectedBorrowing = signal<Borrowing | null>(null);

  // Filtered list
  filteredBorrowings = computed(() => {
    const filter = this.selectedFilter();
    const list = this.borrowings();

    if (filter === 'all') return list;
    if (filter === 'pending') return list.filter(b => b.status === 'Pending');
    if (filter === 'active') return list.filter(b => b.status === 'Borrowed' || b.status === 'Approved');
    if (filter === 'overdue') return list.filter(b => b.status === 'Overdue');
    if (filter === 'returned') return list.filter(b => b.status === 'Returned');
    return list;
  });

  // KPI summaries
  activeCount = computed(() => this.borrowings().filter(b => b.status === 'Borrowed' || b.status === 'Approved').length);
  pendingCount = computed(() => this.borrowings().filter(b => b.status === 'Pending').length);
  overdueCount = computed(() => this.borrowings().filter(b => b.status === 'Overdue').length);
  totalFines = computed(() => this.borrowings().reduce((sum, b) => sum + (b.fineAmount || 0), 0));

  ngOnInit(): void {
    this.loadMyBorrowings();
  }

  loadMyBorrowings(): void {
    const user = this.auth.currentUser();
    if (!user || !user.memberId) {
      this.toast.error('تعذر تحديد حساب العضو، يرجى تسجيل الدخول مجدداً');
      this.loading.set(false);
      return;
    }

    this.loading.set(true);
    this.borrowingService.getByMember(user.memberId).subscribe({
      next: res => {
        if (res.success && res.data) {
          this.borrowings.set(res.data);
        }
        this.loading.set(false);
      },
      error: () => {
        this.toast.error('حدث خطأ أثناء تحميل سجل الاستعارات');
        this.loading.set(false);
      }
    });
  }

  // Requirement: Allow eligible borrowing requests to be cancelled according to system rules
  cancelRequest(item: Borrowing): void {
    const user = this.auth.currentUser();
    if (!user || !user.memberId) return;

    if (item.status !== 'Pending') {
      this.toast.warning('يمكن فقط إلغاء الطلبات التي لا تزال قيد الانتظار');
      return;
    }

    if (confirm(`هل أنت متأكد من إلغاء طلب استعارة "${item.bookTitle}"؟`)) {
      this.borrowingService.cancel(item.borrowingId, { memberId: user.memberId }).subscribe({
        next: res => {
          if (res.success) {
            this.toast.success('تم إلغاء طلب الاستعارة بنجاح');
            this.loadMyBorrowings();
          } else {
            this.toast.error(res.message || 'فشل إلغاء الطلب');
          }
        },
        error: () => this.toast.error('حدث خطأ أثناء إلغاء الطلب')
      });
    }
  }

  payFine(item: Borrowing): void {
    if (confirm(`هل تريد تسديد الغرامة المستحقة بقيمة ${item.fineAmount} د.أ؟`)) {
      this.borrowingService.payFine(item.borrowingId).subscribe({
        next: res => {
          if (res.success) {
            this.toast.success('تم دفع الغرامة بنجاح');
            this.loadMyBorrowings();
          } else {
            this.toast.error(res.message || 'فشل عملية الدفع');
          }
        },
        error: () => this.toast.error('حدث خطأ أثناء الدفع')
      });
    }
  }

  getStatusBadgeClass(status: BorrowingStatus): string {
    switch (status) {
      case 'Pending': return 'status-pending';
      case 'Approved': return 'status-approved';
      case 'Borrowed': return 'status-borrowed';
      case 'Returned': return 'status-returned';
      case 'Overdue': return 'status-overdue';
      case 'Rejected': return 'status-rejected';
      case 'Cancelled': return 'status-cancelled';
      default: return '';
    }
  }

  getStatusArabic(status: BorrowingStatus): string {
    switch (status) {
      case 'Pending': return 'قيد الانتظار';
      case 'Approved': return 'تمت الموافقة';
      case 'Borrowed': return 'مستعار حالياً';
      case 'Returned': return 'تم الإرجاع';
      case 'Overdue': return 'متأخر ومستحق الغرامة';
      case 'Rejected': return 'مرفوض';
      case 'Cancelled': return 'ملغي';
      default: return status;
    }
  }

  viewDetails(item: Borrowing): void {
    this.selectedBorrowing.set(item);
  }

  closeDetails(): void {
    this.selectedBorrowing.set(null);
  }
}
