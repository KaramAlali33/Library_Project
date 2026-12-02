import { Component, OnInit, inject, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ActivatedRoute, RouterLink } from '@angular/router';
import { MemberService } from '../../../core/services/member.service';
import { BorrowingService } from '../../../core/services/borrowing.service';
import { ToastService } from '../../../core/services/toast.service';
import { Member } from '../../../models/member.model';
import { Borrowing } from '../../../models/borrowing.model';

@Component({
  selector: 'app-member-detail',
  standalone: true,
  imports: [CommonModule, RouterLink],
  templateUrl: './member-detail.component.html',
  styleUrl: './member-detail.component.css'
})
export class MemberDetail implements OnInit {
  private route = inject(ActivatedRoute);
  private memberService = inject(MemberService);
  private borrowingService = inject(BorrowingService);
  private toast = inject(ToastService);

  member = signal<Member | null>(null);
  borrowings = signal<Borrowing[]>([]);
  loading = signal<boolean>(true);

  ngOnInit(): void {
    const id = this.route.snapshot.paramMap.get('id');
    if (id) {
      this.loadMemberDetails(+id);
    }
  }

  loadMemberDetails(id: number): void {
    this.loading.set(true);

    this.memberService.getById(id).subscribe({
      next: res => {
        if (res.success && res.data) {
          this.member.set(res.data);
        }
      },
      error: () => this.toast.error('فشل تحميل بيانات العضو')
    });

    this.borrowingService.getByMember(id).subscribe({
      next: res => {
        if (res.success && res.data) {
          this.borrowings.set(res.data);
        }
        this.loading.set(false);
      },
      error: () => this.loading.set(false)
    });
  }
}
