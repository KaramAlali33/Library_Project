import { Component, OnInit, inject, signal, computed } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { BorrowingService } from '../../../core/services/borrowing.service';
import { AuthService } from '../../../core/services/auth.service';
import { ToastService } from '../../../core/services/toast.service';
import { Borrowing, BorrowingStatus } from '../../../models/borrowing.model';

@Component({
  selector: 'app-borrowing-list',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './borrowing-list.component.html',
  styleUrl: './borrowing-list.component.css'
})
export class BorrowingList implements OnInit {
  private borrowingService = inject(BorrowingService);
  public auth = inject(AuthService);
  private toast = inject(ToastService);

  allBorrowings = signal<Borrowing[]>([]);
  loading = signal<boolean>(true);
  searchTerm = signal<string>('');
  selectedTab = signal<string>('all');

  // Modal states
  showReturnModal = signal<boolean>(false);
  showRejectModal = signal<boolean>(false);
  selectedItem = signal<Borrowing | null>(null);
  actionNotes = signal<string>('');
  submitting = signal<boolean>(false);

  // Computed tab counts
  pendingCount = computed(() => this.allBorrowings().filter(b => b.status === 'Pending').length);
  activeCount = computed(() => this.allBorrowings().filter(b => b.status === 'Borrowed' || b.status === 'Approved').length);
  overdueCount = computed(() => this.allBorrowings().filter(b => b.status === 'Overdue').length);
  returnedCount = computed(() => this.allBorrowings().filter(b => b.status === 'Returned').length);

  // Filtered borrowings
  filteredBorrowings = computed(() => {
    let list = this.allBorrowings();
    const tab = this.selectedTab();
    const query = this.searchTerm().trim().toLowerCase();

    // 1. Tab filter
    if (tab === 'pending') {
      list = list.filter(b => b.status === 'Pending');
    } else if (tab === 'approved') {
      list = list.filter(b => b.status === 'Approved');
    } else if (tab === 'borrowed') {
      list = list.filter(b => b.status === 'Borrowed');
    } else if (tab === 'overdue') {
      list = list.filter(b => b.status === 'Overdue');
    } else if (tab === 'returned') {
      list = list.filter(b => b.status === 'Returned');
    }

    // 2. Search query filter (book title, member name, isbn)
    if (query) {
      list = list.filter(b =>
        (b.bookTitle && b.bookTitle.toLowerCase().includes(query)) ||
        (b.memberName && b.memberName.toLowerCase().includes(query)) ||
        (b.bookIsbn && b.bookIsbn.toLowerCase().includes(query))
      );
    }

    return list;
  });

  ngOnInit(): void {
    this.loadBorrowings();
  }

  loadBorrowings(): void {
    this.loading.set(true);
    this.borrowingService.getAll().subscribe({
      next: res => {
        if (res.success && res.data) {
          this.allBorrowings.set(res.data);
        }
        this.loading.set(false);
      },
      error: () => {
        this.toast.error('فشل تحميل قائمة الاستعارات');
        this.loading.set(false);
      }
    });
  }

  getAdminId(): number {
    return this.auth.currentUser()?.roleId || 1;
  }

  // 1. Approve Request
  approveRequest(item: Borrowing): void {
    if (confirm(`هل أنت متأكد من الموافقة على طلب استعارة كتاب "${item.bookTitle}" للعضو "${item.memberName}"؟`)) {
      this.borrowingService.approve(item.borrowingId, { adminId: this.getAdminId() }).subscribe({
        next: res => {
          if (res.success) {
            this.toast.success('تمت الموافقة على طلب الاستعارة بنجاح');
            this.loadBorrowings();
          } else {
            this.toast.error(res.message || 'فشلت عملية الموافقة');
          }
        },
        error: () => this.toast.error('حدث خطأ أثناء الموافقة')
      });
    }
  }

  // 2. Reject Request Modal
  openRejectModal(item: Borrowing): void {
    this.selectedItem.set(item);
    this.actionNotes.set('');
    this.showRejectModal.set(true);
  }

  confirmReject(): void {
    const item = this.selectedItem();
    if (!item) return;

    this.submitting.set(true);
    this.borrowingService.reject(item.borrowingId, {
      adminId: this.getAdminId(),
      notes: this.actionNotes().trim() || 'تم الرفض بواسطة المسؤول'
    }).subscribe({
      next: res => {
        this.submitting.set(false);
        this.showRejectModal.set(false);
        if (res.success) {
          this.toast.info('تم رفض طلب الاستعارة');
          this.loadBorrowings();
        } else {
          this.toast.error(res.message || 'فشلت عملية الرفض');
        }
      },
      error: () => {
        this.submitting.set(false);
        this.toast.error('حدث خطأ أثناء رفض الطلب');
      }
    });
  }

  // 3. Hand Out Book (Approved -> Borrowed)
  handOutBook(item: Borrowing): void {
    if (confirm(`تأكيد تسليم كتاب "${item.bookTitle}" للعضو "${item.memberName}" وبدء فترة الاستعارة؟`)) {
      this.borrowingService.borrow(item.borrowingId, { adminId: this.getAdminId() }).subscribe({
        next: res => {
          if (res.success) {
            this.toast.success('تم تسليم الكتاب بنجاح وبدأت فترة الاستعارة');
            this.loadBorrowings();
          } else {
            this.toast.error(res.message || 'فشلت عملية التسليم');
          }
        },
        error: () => this.toast.error('حدث خطأ أثناء بدء الاستعارة')
      });
    }
  }

  // 4. Record Return Modal (Requirement 8: Return Books Page)
  openReturnModal(item: Borrowing): void {
    this.selectedItem.set(item);
    this.actionNotes.set('');
    this.showReturnModal.set(true);
  }

  confirmReturn(): void {
    const item = this.selectedItem();
    if (!item) return;

    this.submitting.set(true);
    this.borrowingService.return(item.borrowingId, {
      notes: this.actionNotes().trim() || 'تم الإرجاع واستلام النسخة بحالة جيدة'
    }).subscribe({
      next: res => {
        this.submitting.set(false);
        this.showReturnModal.set(false);
        if (res.success) {
          this.toast.success(`تم تسجيل إرجاع كتاب "${item.bookTitle}" وتحديث النسخ المتوفرة بنجاح!`);
          this.loadBorrowings();
        } else {
          this.toast.error(res.message || 'فشل تسجيل الإرجاع');
        }
      },
      error: err => {
        this.submitting.set(false);
        const msg = err?.error?.message || 'حدث خطأ أثناء تسجيل الإرجاع';
        this.toast.error(msg);
      }
    });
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
      case 'Pending': return 'قيد المراجعة';
      case 'Approved': return 'تمت الموافقة (جاهز للاستلام)';
      case 'Borrowed': return 'مستعار حالياً';
      case 'Returned': return 'تم الإرجاع بنجاح';
      case 'Overdue': return 'متأخر (تطبق غرامة)';
      case 'Rejected': return 'مرفوض';
      case 'Cancelled': return 'ملغي من العضو';
      default: return status;
    }
  }
}
