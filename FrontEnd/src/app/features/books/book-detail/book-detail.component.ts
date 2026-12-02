import { Component, OnInit, inject, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ActivatedRoute, Router, RouterLink } from '@angular/router';
import { FormsModule } from '@angular/forms';
import { BookService } from '../../../core/services/book.service';
import { BorrowingService } from '../../../core/services/borrowing.service';
import { BorrowingRuleService } from '../../../core/services/borrowing-rule.service';
import { AuthService } from '../../../core/services/auth.service';
import { ToastService } from '../../../core/services/toast.service';
import { BookDetail as IBookDetail, Author } from '../../../models/book.model';
import { BorrowingRule } from '../../../models/borrowing-rule.model';

@Component({
  selector: 'app-book-detail',
  standalone: true,
  imports: [CommonModule, RouterLink, FormsModule],
  templateUrl: './book-detail.component.html',
  styleUrl: './book-detail.component.css'
})
export class BookDetail implements OnInit {
  private route = inject(ActivatedRoute);
  private router = inject(Router);
  private bookService = inject(BookService);
  private borrowingService = inject(BorrowingService);
  private ruleService = inject(BorrowingRuleService);
  public auth = inject(AuthService);
  private toast = inject(ToastService);

  book = signal<IBookDetail | null>(null);
  activeRule = signal<BorrowingRule | null>(null);
  loading = signal(true);

  // Borrow Modal state
  showBorrowModal = signal(false);
  borrowNotes = signal('');
  submittingBorrow = signal(false);

  // Dates for borrowing
  today = new Date();
  expectedReturnDate = signal<Date | null>(null);

  ngOnInit(): void {
    const id = this.route.snapshot.paramMap.get('id');
    if (id) {
      this.loadBook(+id);
      this.loadActiveRule();
    }
  }

  loadBook(id: number): void {
    this.loading.set(true);
    this.bookService.getById(id).subscribe({
      next: res => {
        if (res.success && res.data) {
          this.book.set(res.data);
        } else {
          this.toast.error('لم يتم العثور على الكتاب المطلوب');
        }
        this.loading.set(false);
      },
      error: () => {
        this.toast.error('حدث خطأ أثناء تحميل بيانات الكتاب');
        this.loading.set(false);
      }
    });
  }

  loadActiveRule(): void {
    this.ruleService.getActive().subscribe({
      next: res => {
        if (res.success && res.data) {
          this.activeRule.set(res.data);
          // Calculate expected return date: today + maxBorrowDays
          const returnDate = new Date();
          returnDate.setDate(returnDate.getDate() + (res.data.maxBorrowDays || 14));
          this.expectedReturnDate.set(returnDate);
        }
      }
    });
  }

  getCoverUrl(cover: string | null | undefined): string {
    return this.bookService.getCoverUrl(cover ?? null);
  }

  openBorrowModal(): void {
    if (!this.auth.isLoggedIn()) {
      this.toast.info('يرجى تسجيل الدخول كعضو لتقديم طلب استعارة');
      this.router.navigate(['/login']);
      return;
    }

    if (this.auth.isAdmin()) {
      this.toast.warning('حساب المسؤول مخصص لإدارة الطلبات. يرجى الدخول بحساب عضو للاستعارة.');
      return;
    }

    const currentBook = this.book();
    if (!currentBook || currentBook.availableCopies <= 0) {
      this.toast.error('عذراً، هذا الكتاب غير متوفر للإعارة حالياً');
      return;
    }

    this.showBorrowModal.set(true);
  }

  closeBorrowModal(): void {
    this.showBorrowModal.set(false);
    this.borrowNotes.set('');
  }

  confirmBorrowRequest(): void {
    const currentBook = this.book();
    const user = this.auth.currentUser();

    if (!currentBook || !user || !user.memberId) {
      this.toast.error('تعذر تحديد حساب العضو، يرجى تسجيل الدخول مجدداً');
      return;
    }

    this.submittingBorrow.set(true);

    this.borrowingService.request({
      memberId: user.memberId,
      bookId: currentBook.bookId,
      notes: this.borrowNotes().trim()
    }).subscribe({
      next: res => {
        this.submittingBorrow.set(false);
        if (res.success) {
          this.toast.success('تم تقديم طلب الاستعارة بنجاح! بانتظار موافقة المسؤول.');
          this.closeBorrowModal();
          this.router.navigate(['/portal/my-borrowings']);
        } else {
          this.toast.error(res.message || 'فشل تقديم طلب الاستعارة');
        }
      },
      error: err => {
        this.submittingBorrow.set(false);
        const msg = err?.error?.message || 'حدث خطأ أثناء تقديم طلب الاستعارة';
        this.toast.error(msg);
      }
    });
  }

  onImgError(event: Event): void {
    (event.target as HTMLImageElement).src = 'assets/no-cover.png';
  }
}
